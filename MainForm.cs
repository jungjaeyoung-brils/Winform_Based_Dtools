using CommunicationTool.Communication;
using System.Net;
using System.Text;

namespace CommunicationTool
{
    public partial class MainForm : Form
    {
        private readonly CommunicationSession _session = new();


        private long _txBytes = 0;
        private long _rxBytes = 0;


        public MainForm()
        {
            InitializeComponent();

            // 공통 데이터 수신
            _session.DataReceived += OnDataReceived;

            // Client 이벤트
            _session.Disconnected += OnClientDisconnected;
            _session.ErrorOccurred += OnClientErrorOccurred;

            //Server 이벤트
            _session.ServerClientConnected += OnServerClientConnected;
            _session.ServerClientDisconnected += OnServerClientDisconnected;
            _session.ServerErrorOccurred += OnServerErrorOccurred;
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
            if (_session.IsActive)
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

                bool connected = await _session.ConnectAsync(ip, port);

                if (!connected)
                    return;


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

                _ = _session.StartClientReceiveAsync();
            }
            catch (Exception ex)
            {


      

                _session.DisconnectClient();

                btnSend.Enabled = false;
                btnTcpConnect.Enabled = true;
                btnTcpDisconnect.Enabled= false;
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

            _session.DisconnectClient();
            UpdateClientDisconnectedUI();

        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (!_session.IsConnected)
                return;

            string message = txtSend.Text;

            if (string.IsNullOrEmpty(message))
                return;

            btnSend.Enabled = false;

            bool updateButton = true;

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

                // 데이터 송신
                bool sent = await _session.SendAsync(data);
                  

                if (!sent)
                {
                    updateButton = false;
                    return;
                }

                // TX 바이트 누적
                _txBytes += data.Length;
                UpdateByteCount();

                // 로그 출력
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
                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                rtbLog.SelectionColor = Color.Red;

                rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [ERR] {ex.Message}\r\n");

                rtbLog.SelectionColor = rtbLog.ForeColor;
                rtbLog.ScrollToCaret();

            }
            finally
            {
                if(updateButton)
                {
                    btnSend.Enabled = _session.IsConnected;
                }
                
            }
        }

        private async void btnServerListen_Click(object sender, EventArgs e)
        {
            if (_session.IsActive)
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
                _session.StartServer(ip, port);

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

                await _session.RunServerAsync();
            }
            catch (Exception ex)
            {
                _session.StopServer();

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


        private void btnServerStop_Click(object sender, EventArgs e)
        {
            StopTcpServer();

        }

        private void StopTcpServer()
        {
            
 

            _session.StopServer();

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


        

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {

            // 프로그램 종료시 이벤트 구독 해제

            // 공통 이벤트 구독 해제
            _session.DataReceived -= OnDataReceived;

            // Client 이벤트 구독 해제
            _session.Disconnected -= OnClientDisconnected;
            _session.ErrorOccurred -= OnClientErrorOccurred;

            // Server 이벤트 구독 해제
            _session.ServerClientConnected -= OnServerClientConnected;
            _session.ServerClientDisconnected -= OnServerClientDisconnected;
            _session.ServerErrorOccurred -= OnServerErrorOccurred;



            // 통신 자원 정리
            _session.DisconnectClient();
            _session.StopServer();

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

            UpdateClientDisconnectedUI();
        }

        //네트워크 오류 발생 시 오류 로그 출력 및 연결 정리
        private void OnClientErrorOccurred(Exception ex)
        {
            rtbLog.SelectionColor = Color.Red;

            rtbLog.AppendText(
                $"[{DateTime.Now:HH:mm:ss.fff}] [ERR] {ex.Message}\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();

            UpdateClientDisconnectedUI();
        }

        private void OnServerClientConnected(EndPoint? remoteEndPoint)
        {

            lblServerStatus.Text = "Connected";
            lblServerStatus.ForeColor = Color.Green;

            tslStatus.Text = "Status: Connected";
            tslStatus.ForeColor = Color.Green;

            btnSend.Enabled = true;

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = Color.Gray;

            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] [SYS] Client Connected: " +
                $"{remoteEndPoint}\r\n");

            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();


        }

        private void OnServerClientDisconnected()
        {

            lblServerStatus.Text = "Listening";
            lblServerStatus.ForeColor = Color.Orange;

            tslStatus.Text = "Status: Listening";
            tslStatus.ForeColor = Color.Orange;

            btnSend.Enabled = false;

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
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


        private void UpdateClientDisconnectedUI()
        {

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
    }
}
