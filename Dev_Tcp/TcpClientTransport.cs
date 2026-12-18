using System.Net.Sockets;

namespace Dev_Tcp
{
    public class TcpClientTransport
    {

        private TcpClient? _client;

        public event Action<byte[]>? DataReceived;
        public event Action? Disconnected;// 서버 자체의 연결 종료
        public event Action<Exception>? ErrorOccurred;

        public async Task<NetworkStream> ConnectAsync(string ip, int port)
        {
            if (_client != null)
                throw new InvalidOperationException("이미 연결 중이거나 연결된 상태입니다.");

            TcpClient client = new TcpClient();
            _client = client;

            try
            {
                await client.ConnectAsync(ip, port);

                return client.GetStream();
            }
            catch
            {
                if (ReferenceEquals(_client, client))
                    _client = null;

                client.Dispose();

                throw;
            }
        }

        public async Task SendAsync(byte[] data)
        {
            TcpClient? client = _client;

            if (client == null)
                throw new InvalidOperationException("TCP Client가 연결되지 않았습니다.");

            NetworkStream stream = client.GetStream();

            await stream.WriteAsync(data, 0, data.Length);
        }

        public void Disconnect()
        {
            TcpClient? client = _client;
            _client = null;

            client?.Dispose();
        }

        

        public async Task ReceiveLoopAsync()
        {
            TcpClient? client = _client;

            if (client == null)
                throw new InvalidOperationException(
                    "TCP Client가 연결되어 있지 않습니다.");

            byte[] buffer = new byte[1024];

            while(ReferenceEquals(_client, client))
            {
                int bytesRead;

                try
                {
                    NetworkStream stream = client.GetStream();

                    bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                }catch (Exception ex)
                {
                    // 클라이언트 Disconnect시 TcpServerTransport.cs 에서 _client가 null 이 된다.
                    if (ReferenceEquals(_client, client))
                    {
                        ErrorOccurred?.Invoke(ex);
                    }

                    return;

                }

                if (!ReferenceEquals(_client, client))
                    return;

                //상대방 연결 종료 알림
                if(bytesRead == 0)
                {
                    Disconnected?.Invoke();
                    return;
                }

                byte[] data = buffer.AsSpan(0, bytesRead).ToArray();

                DataReceived?.Invoke(data);

            }
        }
    }
}
