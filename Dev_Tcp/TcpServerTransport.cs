using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Dev_Tcp
{
    public class TcpServerTransport
    {
        private TcpListener? _listener;
        private TcpClient? _client;

        //이벤트
        public event Action<byte[]>? DataReceived;
        public event Action? ClientDisconnected;// 클라이언트의 연결 종료
        public event Action<Exception>? ErrorOccurred;

        public EndPoint? RemoteEndPoint
            => _client?.Client.RemoteEndPoint;

        public void Start(IPAddress ip, int port)
        {
            if (_listener != null)
                throw new InvalidOperationException("이미 서버가 실행중입니다.");

            _listener = new TcpListener(ip, port);

            try
            {
                _listener.Start();
            }
            catch
            {
                _listener.Stop();
                _listener = null;

                throw;
            }
        }

        public async Task<NetworkStream> AcceptClientAsync()
        {
            TcpListener listener = _listener ?? throw new InvalidOperationException(
                "서버가 실행되지 않았습니다.");

            if (_client != null)
                throw new InvalidOperationException("이미 연결된 클라이언트가 있습니다.");

            TcpClient client =
                await listener.AcceptTcpClientAsync();

            if(!ReferenceEquals(_listener, listener) || _client != null)
            {
                client.Dispose();

                throw new InvalidOperationException("유효하지 않은 연결입니다.");
            }

            try
            {
                NetworkStream stream = client.GetStream();

                _client = client;

                return stream;
            }
            catch
            {
                client.Dispose();
                throw;
            }
        }

        public async Task SendAsync(byte[] data)
        {
            TcpClient? client = _client;

            if(client == null)
                throw new InvalidOperationException("연결된 Client가 없습니다.");

            NetworkStream stream = client.GetStream();

            await stream.WriteAsync(data, 0, data.Length);
        }


        public void DisconnectClient()
        {
            TcpClient? client = _client;

            _client = null;
            client?.Dispose();
        }

        public void Stop()
        {
            TcpListener? listener = _listener;
            _listener?.Stop();

            DisconnectClient();
        }

        public async Task ReceiveLoopAsync()
        {
            TcpClient? client = _client;

            if (client == null)
                throw new InvalidOperationException("연결된 TCP Client가 없습니다.");
            byte[] buffer = new byte[1024];

            while (ReferenceEquals(_client, client))
            {
                int bytesRead;

                try
                {
                    NetworkStream stream = client.GetStream();

                    bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                }catch (Exception ex)
                {
                    if(ReferenceEquals(_client, client))
                    {
                        ErrorOccurred?.Invoke(ex);
                    }

                    return;
                }

                // 이전 클라이언트의 비동기 작업이 새로운 연결에 영향을 주는 것을 방지하는 코드
                if (!ReferenceEquals(_client, client))
                    return;

                if(bytesRead == 0)
                {
                    ClientDisconnected?.Invoke();
                    return;
                }

                byte[] data = buffer.AsSpan(0, bytesRead).ToArray();

                DataReceived?.Invoke(data);
            }
        }
    }
}
