using System.Net;
using System.Net.Sockets;
using System.Text;

namespace CommunicationTool
{
    public partial class MainForm : Form
    {

        private TcpClient? _tcpClient;
        private NetworkStream? _networkStream;
        private TcpListener? _tcpListener;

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
            if (_tcpClient != null || _tcpListener != null)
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

            try
            {
                _tcpClient = new TcpClient();

                await _tcpClient.ConnectAsync(ip, port);

                _networkStream = _tcpClient.GetStream();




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

                _ = ReceiveDataAsync(_networkStream);
            }
            catch (Exception ex)
            {
                _tcpClient?.Dispose();
                _tcpClient = null;

                _networkStream = null;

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
            _networkStream?.Dispose();
            _networkStream = null;

            _tcpClient?.Close();
            _tcpClient = null;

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

                await stream.WriteAsync(data, 0, data.Length);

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

        private async Task ReceiveDataAsync(NetworkStream stream)
        {
            byte[] buffer = new byte[1024];


            try
            {

                while (ReferenceEquals(_networkStream, stream)) // 현재 연결이 수신되는 동안 반복해서 데이터 수신
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                    if (!ReferenceEquals(_networkStream, stream))
                        return;

                    if (bytesRead == 0)
                    {

                        rtbLog.SelectionStart = rtbLog.TextLength;
                        rtbLog.SelectionLength = 0;
                        rtbLog.SelectionColor = Color.Gray;

                        rtbLog.AppendText(
                            $"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Remote disconnected\r\n");

                        rtbLog.SelectionColor = rtbLog.ForeColor;
                        rtbLog.ScrollToCaret();

                        break;
                    }

                    //수신 바이트 누적
                    _rxBytes += bytesRead;
                    UpdateByteCount();

                    string message = Encoding.ASCII.GetString(buffer, 0, bytesRead); // RX 방향

                    if (rdoHex.Checked)
                    {
                        message = BitConverter.ToString(buffer, 0, bytesRead).Replace("-", " ");
                    }
                    else
                    {
                        message = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    }

                    rtbLog.SelectionStart = rtbLog.TextLength;
                    rtbLog.SelectionLength = 0;
                    rtbLog.SelectionColor = Color.Green;


                    rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [RX] {message}\r\n");

                    rtbLog.SelectionColor = rtbLog.ForeColor;
                    rtbLog.ScrollToCaret();
                }
            }
            catch (Exception ex)
            {
                if (ReferenceEquals(_networkStream, stream))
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
                if (ReferenceEquals(_networkStream, stream))
                {
                    if (_tcpListener != null)
                    {
                        DisconnectServerClient();
                    }
                    else
                    {
                        DisconnectTcp();
                    }
                }
            }
        }

        private void btnServerListen_Click(object sender, EventArgs e)
        {
            if (_tcpClient != null || _tcpListener != null)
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

            try
            {
                _tcpListener = new TcpListener(ip, port);

                _tcpListener.Start();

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

                _ = AcceptClientAsync(_tcpListener);
            }
            catch (Exception ex)
            {
                _tcpListener?.Stop();
                _tcpListener = null;

                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                rtbLog.SelectionColor = Color.Red;

                rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [ERR] {ex.Message}\r\n");

                rtbLog.SelectionColor = rtbLog.ForeColor;
                rtbLog.ScrollToCaret();
            }
        }

        private async Task AcceptClientAsync(TcpListener listener)
        {
            try
            {
                TcpClient client =
                    await listener.AcceptTcpClientAsync();

                if (!ReferenceEquals(_tcpListener, listener))
                {
                    client.Close();
                    return;
                }

                _tcpClient = client;
                _networkStream = _tcpClient.GetStream();

                lblServerStatus.Text = "Connected";
                lblServerStatus.ForeColor = Color.Green;

                tslStatus.Text = "Status: Connected";
                tslStatus.ForeColor = Color.Green;

                btnSend.Enabled = true;

                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                rtbLog.SelectionColor = Color.Gray;

                rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Client Connected: " +
                    $"{_tcpClient.Client.RemoteEndPoint}\r\n");

                rtbLog.SelectionColor = rtbLog.ForeColor;
                rtbLog.ScrollToCaret();
                _ = ReceiveDataAsync(_networkStream);

            }
            catch (Exception ex)
            {
                if (ReferenceEquals(_tcpListener, listener))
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
            _tcpListener?.Stop();
            _tcpListener = null;

            _networkStream?.Dispose();
            _networkStream = null;

            _tcpClient?.Close();
            _tcpClient = null;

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
            _networkStream?.Dispose();
            _networkStream = null;

            _tcpClient?.Close();
            _tcpClient = null;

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
            if (_tcpListener != null)
            {
                _ = AcceptClientAsync(_tcpListener);
            }

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            TcpListener? listener = _tcpListener;
            NetworkStream? stream = _networkStream;
            TcpClient? client = _tcpClient;

            _tcpListener = null;
            _networkStream = null;
            _tcpClient = null;

            listener?.Stop();
            stream?.Dispose();
            client?.Close();
        }
    }
}
