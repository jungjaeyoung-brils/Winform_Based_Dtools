using Dev_Tcp;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Net;

namespace Communication.Core
{
    public class CommunicationSession
    {
        // 통신 객체
        private TcpClientTransport? _clientTransport;
        private TcpServerTransport? _serverTransport;

        public CommunicationState State { get; private set; }
            = CommunicationState.Disconnected;

        // 현재 연결 스트림
        private NetworkStream? _networkStream;

        
        // 현재 속성 구성
        // 현재 연결 스트림이 존재하는지 여부
        public bool IsConnected => _networkStream != null;

        // 현재 통신 기능이 사용 중인지 여부
        public bool IsActive => _clientTransport != null || _serverTransport != null;


        // 이벤트

        // 공통 데이터 수신 이벤트
        public event Action<byte[]>? DataReceived;
        
        // Client 이벤트
        public event Action? Disconnected;
        public event Action<Exception>? ErrorOccurred;

        // Server 이벤트
        public event Action<EndPoint?>? ServerClientConnected;
        public event Action? ServerClientDisconnected;
        public event Action<Exception>? ServerErrorOccurred;


        private void ChangeState(CommunicationState newState)
        {
            if (State == newState)
                return;
            State = newState;
        }

        public async Task<bool> ConnectAsync(string ip, int port)
        {
            if(IsActive)
            {
                throw new InvalidOperationException("이미 통신이 진행중입니다.");
            }

            var transport = new TcpClientTransport();

            _clientTransport = transport;

            try
            {
                NetworkStream stream = await transport.ConnectAsync(ip, port);

                if(!ReferenceEquals(_clientTransport, transport))
                {
                    transport.Disconnect();
                    return false;
                }

                _networkStream = stream;

                return true;
            }
            catch
            {
                if(!ReferenceEquals(_clientTransport, transport))
                {
                    transport.Disconnect();
                    return false;
                }

                _clientTransport = null;
                _networkStream = null;

                transport.Disconnect();

                throw;
            }
        }

        public void DisconnectClient()
        {
            TcpClientTransport? transport = _clientTransport;

            if (transport == null)
                return;

            _clientTransport = null;
            _networkStream = null;

            transport.Disconnect();
        }

        private void OnClientDataReceived(byte[] data)
        {
            DataReceived?.Invoke(data);
        }

        private void OnClientDisconnected()
        {
            DisconnectClient();
            Disconnected?.Invoke();
        }

        private void OnClientErrorOccurred(Exception ex)
        {
            DisconnectClient();

            ErrorOccurred?.Invoke(ex);
        }

        public async Task StartClientReceiveAsync()
        {
            TcpClientTransport? transport = _clientTransport;

            if (transport == null)
                throw new InvalidOperationException("TCP Client가 연결되어 있지 않습니다.");

            // 이벤트 구독
            transport.DataReceived += OnClientDataReceived;
            transport.Disconnected += OnClientDisconnected;
            transport.ErrorOccurred += OnClientErrorOccurred;

            try
            {
                await transport.ReceiveLoopAsync();
            }catch (Exception ex)
            {
                if(ReferenceEquals(_clientTransport, transport))
                {
                    OnClientErrorOccurred(ex);
                }
            }
            finally
            {
                // 이벤트 구독 해제
                transport.DataReceived -= OnClientDataReceived;
                transport.Disconnected -= OnClientDisconnected;
                transport.ErrorOccurred -= OnClientErrorOccurred;
            }
        }

        public void StartServer(IPAddress ip, int port)
        {
            if(_clientTransport != null || _serverTransport != null)
            {
                throw new InvalidOperationException("이미 통신이 진행 중입니다.");
            }

            var transport = new TcpServerTransport();

            try
            {
                transport.Start(ip, port);

                _serverTransport = transport;
            }
            catch
            {
                transport.Stop();

                throw;
            }
        }

        public void StopServer()
        {
            TcpServerTransport? transport = _serverTransport;

            if (transport == null)
                return;

            _serverTransport = null;
            _networkStream = null;

            transport.Stop();
        }

        private void OnServerDataReceived(byte[] data)
        {
            DataReceived?.Invoke(data);
        }

        private void OnServerErrorOccurred(Exception ex)
        {
            ServerErrorOccurred?.Invoke(ex);
        }

        

        private async Task StartServerReceiveAsync(TcpServerTransport transport)
        {
            //이벤트 구독
            transport.DataReceived += OnServerDataReceived;
            transport.ErrorOccurred += OnServerErrorOccurred;

            try
            {
                await transport.ReceiveLoopAsync();
            }
            finally
            {
                //이벤트 구독 해제
                transport.DataReceived -= OnServerDataReceived;
                transport.ErrorOccurred -= OnServerErrorOccurred;
            }
        }

        public async Task RunServerAsync()
        {
            TcpServerTransport? transport = _serverTransport;

            if (transport == null)
                throw new InvalidOperationException("TCP Server가 실행되어 있지 않습니다.");

            while(ReferenceEquals(_serverTransport, transport))
            {
                NetworkStream stream;

                try
                {
                    //Client 접속 대기
                    stream = await transport.AcceptClientAsync();
                }
                catch
                {
                    // 사용자가 서버를 종료한 경우
                    if (!ReferenceEquals(_serverTransport, transport))
                        return;

                    // 실제 접속 대기 오류
                    StopServer();
                    throw;
                }

                if (!ReferenceEquals(_serverTransport, transport))
                    return;

                _networkStream = stream;

                try
                {
                    // Client 접속 알림
                    ServerClientConnected?.Invoke(transport.RemoteEndPoint);

                    //데이터 수신 시작
                    await StartServerReceiveAsync(transport);
                }
                finally
                {
                    if(ReferenceEquals(_serverTransport, transport) && ReferenceEquals(_networkStream, stream))
                    {
                        //현재 Client 연결 정리
                        _networkStream = null;

                        transport.DisconnectClient();

                        //연결 종료 알림
                        ServerClientDisconnected?.Invoke();
                    }
                }
            }
        }

        public async Task<bool> SendAsync(byte[] data)
        {
            NetworkStream? stream = _networkStream;

            if (stream == null)
            {
                throw new InvalidOperationException("통신이 연결되어 있지 않습니다.");
            }

            ArgumentNullException.ThrowIfNull(data);

            if (data.Length == 0)
                return false;

            try
            {

                if (_clientTransport != null)
                {
                    await _clientTransport.SendAsync(data);
                }
                else if (_serverTransport != null)
                {
                    await _serverTransport.SendAsync(data);
                }
                else
                {
                    throw new InvalidOperationException("사용 가능한 통신 객체가 없습니다");
                }

                return ReferenceEquals(_networkStream, stream);
            }
            catch
            {
                if(!ReferenceEquals(_networkStream, stream))
                    return false;

                throw;
            }
        }



    }
}
