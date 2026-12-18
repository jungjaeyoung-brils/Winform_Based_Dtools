using System.Net;
using System.Net.Sockets;
using System.Text;
using Dev_Tcp;

namespace CommunicationTool
{
    public partial class MainForm : Form
    {

        private TcpServerTransport? _serverTransport;
        private NetworkStream? _networkStream;
        private TcpClientTransport? _clientTransport;

        private long _txBytes = 0;
        private long _rxBytes = 0;


        public MainForm()
        {
            InitializeComponent();

        }


        

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();

            _txBytes = 0;
            _rxBytes = 0;

            UpdateByteCount();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkLF_CheckedChanged(object sender, EventArgs e)
        {

        }

        private async void btnTcpConnect_Click(object sender, EventArgs e)
        {
            if (_clientTransport != null || _serverTransport!= null)
                return;

            string ip = txtTcpIp.Text.Trim();

            if (!int.TryParse(txtTcpPort.Text, out int port)
                || port < 1 || port > 65535)
            {
                MessageBox.Show("올바른 Port를 입력하세요.");
                return;
            }

            btnTcpConnect.Enabled = false;
            btnServerListen.Enabled = false;

            var transport = new TcpClientTransport();
            _clientTransport = transport;

            try
            {
                
                NetworkStream stream = await transport.ConnectAsync(ip, port);

                if (!ReferenceEquals(_clientTransport, transport))
                    return;

                _networkStream = stream;


                lblTcpStatus.Text = "Connected";
                lblTcpStatus.ForeColor = Color.Green;

                tslStatus.Text = "Status: Connected";
                tslStatus.ForeColor = Color.Green;

                btnTcpDisconnect.Enabled = true;
                btnServerListen.Enabled = false;
                btnSend.Enabled = true;


                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                rtbLog.SelectionColor = Color.Gray;

                rtbLog.AppendText(
                    $"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Connected to {ip}:{port}\r\n");

                rtbLog.SelectionColor = rtbLog.ForeColor;
                rtbLog.ScrollToCaret();

                _ = StartClientReceiveAsync(_clientTransport);
            }
            catch (Exception ex)
            {
                if (!ReferenceEquals(_clientTransport, transport))
                    return;

                _clientTransport = null;
                _networkStream = null;

                transport.Disconnect();

                btnSend.Enabled = false;
                btnTcpConnect?.Enabled = true;
                btnServerListen.Enabled = true;

                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                rtbLog.SelectionColor = Color.Red;

                rtbLog.AppendText(
                    $"[{DateTime.Now:HH:mm:ss.fff}] [ERR] {ex.Message}\r\n");

                rtbLog.SelectionColor = rtbLog.ForeColor;
                rtbLog.ScrollToCaret();
            }
        }

        private void btnTcpDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectTcp();
        }

        private void DisconnectTcp()
        {

            _networkStream = null;

            _clientTransport?.Disconnect();
            _clientTransport = null;

            lblTcpStatus.Text = "Disconnected";
            lblTcpStatus.ForeColor = Color.Red;

            tslStatus.Text = "Status: Disconnected";
            tslStatus.ForeColor = Color.Red;

            btnTcpConnect.Enabled = true;
            btnSend.Enabled = false;
            btnTcpDisconnect.Enabled = false;
            btnServerListen.Enabled = true;

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = Color.Gray;

            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Disconnected\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            NetworkStream? stream = _networkStream;
            if (stream == null)
                return;

            string message = txtSend.Text;

            if (string.IsNullOrEmpty(message))
                return;

            btnSend.Enabled = false;

            try
            {
                byte[] data;

                if (rdoHex.Checked)
                {
                    data = ConvertHexToBytes(message);
                }
                else
                {
                    data = Encoding.ASCII.GetBytes(message);
                }

                // CR / LF 추가
                data = AppendCrLf(data);

                if (data.Length == 0)
                    return;

                //Transport 객체를 통해 데이터 송신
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
                    return;
                }
                  

                if (!ReferenceEquals(_networkStream, stream))
                    return;

                //송신 바이트 누적
                _txBytes += data.Length;
                UpdateByteCount();

                ///기존 로그 변경하지 않고 새로운 로그 색상을 적용하기 위해 커서 위치 변경 코드
                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                
                rtbLog.SelectionColor = Color.Blue;

                rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [TX] {message}\r\n");

                rtbLog.SelectionColor = rtbLog.ForeColor;
                rtbLog.ScrollToCaret();

            }
            catch (FormatException)
            {
                MessageBox.Show("올바른 HEX 데이터를 입력하세요.");
            }
            catch (Exception ex)
            {
                if(ReferenceEquals(_networkStream, stream))
                {

                    rtbLog.SelectionStart = rtbLog.TextLength;
                    rtbLog.SelectionLength = 0;
                    rtbLog.SelectionColor = Color.Red;

                    rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [ERR] {ex.Message}\r\n");

                    rtbLog.SelectionColor = rtbLog.ForeColor;
                    rtbLog.ScrollToCaret();
                }
                
            }
            finally
            {
                if(ReferenceEquals(_networkStream, stream))
                {
                    btnSend.Enabled = true;

                }
                
            }
        }

        private void btnServerListen_Click(object sender, EventArgs e)
        {
            if (_clientTransport != null || _serverTransport != null)
                return;

            if (!IPAddress.TryParse(txtServerIp.Text, out IPAddress? ip))
            {
                MessageBox.Show("유효하지 않은 IP Address 입니다.");
                return;
            }

            if (!int.TryParse(txtServerPort.Text, out int port)
                || port < 1 || port > 65535)
            {
                MessageBox.Show("유효하지 않은 Port 입니다.");
                return;
            }

            var transport = new TcpServerTransport();
            _serverTransport = transport;

            try
            {
                transport.Start(ip, port);

                lblServerStatus.Text = "Listening";
                lblServerStatus.ForeColor = Color.Orange;

                tslStatus.Text = "Status: Listening";
                tslStatus.ForeColor = Color.Orange;

                btnServerListen.Enabled = false;
                btnServerStop.Enabled = true;
                btnTcpConnect.Enabled = false;
                btnSend.Enabled = false;

                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                rtbLog.SelectionColor = Color.Gray;

                rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Listening on {ip}:{port}\r\n");
                
                rtbLog.SelectionColor = rtbLog.ForeColor;
                rtbLog.ScrollToCaret();

                _ = AcceptClientAsync(transport);
            }
            catch (Exception ex)
            {
                _serverTransport = null;
                transport.Stop();

                btnServerListen.Enabled = true;
                btnServerStop.Enabled = false;
                btnTcpConnect.Enabled = true;
                btnSend.Enabled = false;

                lblServerStatus.Text = "Stopped";
                lblServerStatus.ForeColor = Color.Red;

                tslStatus.Text = "Status: Stopped";
                tslStatus.ForeColor = Color.Red;

                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                rtbLog.SelectionColor = Color.Red;

                rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [ERR] {ex.Message}\r\n");

                rtbLog.SelectionColor = rtbLog.ForeColor;
                rtbLog.ScrollToCaret();
            }
        }

        private async Task AcceptClientAsync(TcpServerTransport transport)
        {
            try
            {
                NetworkStream stream =
                    await transport.AcceptClientAsync();

                if (!ReferenceEquals(_serverTransport, transport))
                {
                    return;
                }


                _networkStream = stream;

                lblServerStatus.Text = "Connected";
                lblServerStatus.ForeColor = Color.Green;

                tslStatus.Text = "Status: Connected";
                tslStatus.ForeColor = Color.Green;

                btnSend.Enabled = true;

                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                rtbLog.SelectionColor = Color.Gray;

                rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Client Connected: " +
                    $"{transport.RemoteEndPoint}\r\n");

                rtbLog.SelectionColor = rtbLog.ForeColor;
                rtbLog.ScrollToCaret();
                _ = StartServerReceiveAsync(transport, stream);

            }
            catch (Exception ex)
            {
                if (ReferenceEquals(_serverTransport, transport))
                {
                    rtbLog.SelectionStart = rtbLog.TextLength;
                    rtbLog.SelectionLength = 0;
                    rtbLog.SelectionColor = Color.Red;

                    rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [ERR] {ex.Message}\r\n");

                    rtbLog.SelectionColor = rtbLog.ForeColor;
                    rtbLog.ScrollToCaret();

                    StopTcpServer();
                }
            }

        }

        private void btnServerStop_Click(object sender, EventArgs e)
        {
            StopTcpServer();

        }

        private void StopTcpServer()
        {
            TcpServerTransport? transport = _serverTransport;

            _serverTransport = null;
            _networkStream = null;

            transport?.Stop();

            lblServerStatus.Text = "Stopped";
            lblServerStatus.ForeColor = Color.Red;

            tslStatus.Text = "Status: Stopped";
            tslStatus.ForeColor = Color.Red;

            btnServerListen.Enabled = true;
            btnServerStop.Enabled = false;
            btnTcpConnect.Enabled = true;
            btnSend.Enabled = false;

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = Color.Gray;

            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Server stopped\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
        }

        //사용자가 바이트 사이에 공백을 입력할 수 있어야 함
        private byte[] ConvertHexToBytes(string message)
        {
            message = message.Replace(" ", "");
            message = message.Replace("\r", "");
            message = message.Replace("\n", "");
            message = message.Replace("\t", "");

            return Convert.FromHexString(message);

        }

        private byte[] AppendCrLf(byte[] data)
        {
            List<byte> result = new List<byte>(data);

            if (chkCR.Checked)
            {
                result.Add(0x0D);
            }

            if (chkLF.Checked)
            {
                result.Add(0x0A);
            }

            return result.ToArray();
        }

        private void UpdateByteCount()
        {
            tslTxBytes.Text = $"TX: {_txBytes:N0} Bytes";
            tslRxBytes.Text = $"RX: {_rxBytes:N0} Bytes";
        }


        private void DisconnectServerClient()
        {
            _networkStream = null;

            _serverTransport?.DisconnectClient();

            lblServerStatus.Text = "Listening";
            lblServerStatus.ForeColor = Color.Orange;

            tslStatus.Text = "Status: Listening";
            tslStatus.ForeColor = Color.Orange;

            btnSend.Enabled = false;
            btnServerListen.Enabled = false;
            btnServerStop.Enabled = true;
            btnTcpConnect.Enabled = false;
            btnTcpDisconnect.Enabled = false;

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = Color.Gray;

            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Waiting for a new client...\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
            if (_serverTransport != null)
            {
                _ = AcceptClientAsync(_serverTransport);
            }

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            TcpClientTransport? client = _clientTransport;
            TcpServerTransport? server = _serverTransport;


            _clientTransport = null;
            _serverTransport = null;
            _networkStream = null;

            client?.Disconnect();
            server?.Stop();
        }

        private void OnDataReceived(byte[] data)
        {
            _rxBytes += data.Length;
            UpdateByteCount();

            string message;

            if (rdoHex.Checked)
            {
                message = BitConverter.ToString(data).Replace("-", " ");
            }
            else
            {
                message = Encoding.ASCII.GetString(data); // RX 방향
            }

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = Color.Green;


            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [RX] {message}\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
        }

        private void OnClientDisconnected()
        {
            rtbLog.SelectionColor = Color.Blue;

            rtbLog.AppendText(
                $"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Remote disconnected\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();

            DisconnectTcp();
        }

        //네트워크 오류 발생 시 오류 로그 출력 및 연결 정리
        private void OnClientErrorOccurred(Exception ex)
        {
            rtbLog.SelectionColor = Color.Red;

            rtbLog.AppendText(
                $"[{DateTime.Now:HH:mm:ss.fff}] [ERR] {ex.Message}\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();

            DisconnectTcp();
        }

        private async Task StartClientReceiveAsync(TcpClientTransport transport)
        {
            //이벤트 구독
            transport.DataReceived += OnDataReceived;
            transport.Disconnected += OnClientDisconnected;
            transport.ErrorOccurred += OnClientErrorOccurred;

            try
            {
                await transport.ReceiveLoopAsync();
            }
            catch (Exception ex)
            {
                if(ReferenceEquals(_clientTransport, transport))
                {
                    OnClientErrorOccurred(ex);
                }
            }
            finally
            {
                //이벤트 구독 해제
                transport.DataReceived -= OnDataReceived;
                transport.Disconnected -= OnClientDisconnected;
                transport.ErrorOccurred -= OnClientErrorOccurred;
            }
        }

        private void OnServerClientDisconnected()
        {
            rtbLog.SelectionColor = Color.Blue;

            rtbLog.AppendText(
                $"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Client disconnected\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
        }

        private void OnServerErrorOccurred(Exception ex)
        {
            rtbLog.SelectionColor = Color.Red;

            rtbLog.AppendText(
                $"[{DateTime.Now:HH:mm:ss.fff}] [ERR] {ex.Message}\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
        }

        private async Task StartServerReceiveAsync(
            TcpServerTransport transport, NetworkStream stream)
        {
            //이벤트 구독
            transport.DataReceived += OnDataReceived;
            transport.ClientDisconnected += OnServerClientDisconnected;
            transport.ErrorOccurred += OnServerErrorOccurred;

            try
            {
                await transport.ReceiveLoopAsync();
            }catch(Exception ex)
            {
                if(ReferenceEquals(_serverTransport,transport) && ReferenceEquals(_networkStream, stream))
                {
                    OnServerErrorOccurred(ex);
                }
            }
            finally
            {
                //이벤트 구독 해제
                transport.DataReceived -= OnDataReceived;
                transport.ClientDisconnected -= OnServerClientDisconnected;
                transport.ErrorOccurred -= OnServerErrorOccurred;

                // 현재 연결의 경우에만 정리
                if(ReferenceEquals(_serverTransport,transport) 
                    && ReferenceEquals(_networkStream, stream))
                {
                    DisconnectServerClient();
                }
            }
        }
    }
}
