using Communication.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Net;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationTool.WPF.ViewModels;

public partial class MainViewModel : ObservableObject, IDisposable
{
    private readonly CommunicationSession _session = new();
    private bool _closed;
    private long _txBytes, _rxBytes;

    [ObservableProperty] private string tcpIp = "127.0.0.1";
    [ObservableProperty] private int tcpPort = 5000;
    [ObservableProperty] private string serverIp = "127.0.0.1";
    [ObservableProperty] private int serverPort = 5000;
    [ObservableProperty] private string sendMessage = "";
    [ObservableProperty] private bool isHex;
    [ObservableProperty] private bool appendCr;
    [ObservableProperty] private bool appendLf;

    [ObservableProperty] private string statusText = "Status: Disconnected";
    [ObservableProperty] private string clientStatus = "Disconnected";
    [ObservableProperty] private string serverStatus = "Stopped";
    [ObservableProperty] private string clientLamp = "Off";
    [ObservableProperty] private string serverLamp = "Off";
    [ObservableProperty] private bool canStart = true;
    [ObservableProperty] private bool canDisconnect;
    [ObservableProperty] private bool canStop;
    [ObservableProperty] private bool canSend;

    public string TxText => $"TX: {_txBytes:N0} Bytes";
    public string RxText => $"RX: {_rxBytes:N0} Bytes";
    public ObservableCollection<string> Logs { get; } = new();

    public MainViewModel()
    {
        _session.DataReceived += OnDataReceived;
        _session.Disconnected += OnClientDisconnected;
        _session.ErrorOccurred += OnClientError;
        _session.ServerClientConnected += OnServerConnected;
        _session.ServerClientDisconnected += OnServerDisconnected;
        _session.ServerErrorOccurred += OnServerError;
        Log("SYS", "Communication Tool Started");
    }

    // 세션의 실제 연결 상태를 기준으로 버튼과 표시등을 함께 갱신한다.
    private void Refresh(bool server, string status, bool alarm = false)
    {
        if (_closed) return;
        CanStart = !_session.IsActive;
        CanStop = server && _session.IsActive;
        CanDisconnect = !server && _session.IsConnected;
        CanSend = _session.IsConnected;
        string lamp = alarm ? "Alarm" : _session.IsConnected ? "Normal"
                          : _session.IsActive ? "Warning" : "Off";
        ClientLamp = server ? "Off" : lamp;
        ServerLamp = server ? lamp : "Off";
        ClientStatus = server ? "Disconnected" : status;
        ServerStatus = server ? status : "Stopped";
        StatusText = $"Status: {status}";
    }

    [RelayCommand]
    private async Task ConnectAsync()
    {
        if (_closed || _session.IsActive) return;
        string ip = TcpIp.Trim();
        int port = TcpPort;
        if (!IPAddress.TryParse(ip, out _) || port is < 1 or > 65535)
        {
            Log("ERR", "Client IP 주소와 포트(1~65535)를 확인하세요.");
            return;
        }

        try
        {
            // UI 스레드에서 시작해 기존 세션의 await 이후에도 UI 컨텍스트를 유지한다.
            var connecting = _session.ConnectAsync(ip, port);
            Refresh(false, "Connecting");
            if (!await connecting || _closed) return;

            Refresh(false, "Connected");
            Log("SYS", $"Connected to {ip}:{port}");
            await _session.StartClientReceiveAsync();
        }
        catch (Exception ex)
        {
            if (_closed) return;
            _session.DisconnectClient();
            OnClientError(ex);
        }
    }

    [RelayCommand]
    private void Disconnect()
    {
        if (_closed || !CanDisconnect) return;
        _session.DisconnectClient();
        Refresh(false, "Disconnected");
        Log("SYS", "Disconnected");
    }

    private void OnClientDisconnected()
    {
        Refresh(false, "Disconnected");
        Log("SYS", "Remote disconnected");
    }

    private void OnClientError(Exception ex)
    {
        Refresh(false, "Disconnected", true);
        Log("ERR", ex.Message);
    }

    [RelayCommand]
    private async Task ListenAsync()
    {
        if (_closed || _session.IsActive) return;
        int port = ServerPort;
        if (!IPAddress.TryParse(ServerIp.Trim(), out var ip) || port is < 1 or > 65535)
        {
            Log("ERR", "Server IP 주소와 포트(1~65535)를 확인하세요.");
            return;
        }

        try
        {
            _session.StartServer(ip, port);
            Refresh(true, "Listening");
            Log("SYS", $"Listening on {ip}:{port}");
            // 다음 접속 대기도 세션에서 처리하므로 한 번만 호출한다.
            await _session.RunServerAsync();
        }
        catch (Exception ex)
        {
            if (_closed) return;
            _session.StopServer();
            Refresh(true, "Stopped", true);
            Log("ERR", ex.Message);
        }
    }

    [RelayCommand]
    private void Stop()
    {
        if (_closed || !CanStop) return;
        _session.StopServer();
        Refresh(true, "Stopped");
        Log("SYS", "Server stopped");
    }

    private void OnServerConnected(EndPoint? peer)
    {
        Refresh(true, "Connected");
        Log("SYS", $"Client connected: {peer}");
    }

    private void OnServerDisconnected()
    {
        Refresh(true, "Listening");
        Log("SYS", "Client disconnected. Listening...");
    }

    private void OnServerError(Exception ex) => Log("ERR", ex.Message);

    [RelayCommand]
    private async Task SendAsync()
    {
        if (_closed || !_session.IsConnected || string.IsNullOrEmpty(SendMessage)) return;
        bool hex = IsHex;
        try
        {
            var data = BuildPayload(SendMessage, hex, AppendCr, AppendLf);
            if (data.Length == 0) return;
            // 송신 중 연결이 바뀐 경우 세션이 false를 반환한다.
            if (!await _session.SendAsync(data) || _closed) return;
            _txBytes += data.Length;
            OnPropertyChanged(nameof(TxText));
            Log("TX", Display(data, hex));
        }
        catch (Exception ex)
        {
            Log("ERR", ex.Message);
        }
    }

    private static byte[] BuildPayload(string input, bool hex, bool cr, bool lf)
    {
        byte[] bytes;
        if (hex)
        {
            string digits = input.Replace(" ", "").Replace("-", "").Replace("\t", "")
                                 .Replace("\r", "").Replace("\n", "");
            if (digits.Length == 0) return Array.Empty<byte>();
            try { bytes = Convert.FromHexString(digits); }
            catch (FormatException)
            {
                throw new FormatException("HEX는 두 자리씩 입력하세요. 예: 48 45 4C 4C 4F");
            }
        }
        else
        {
            foreach (char c in input)
                if (c > 127) throw new FormatException("ASCII 범위를 벗어난 문자가 있습니다.");
            bytes = Encoding.ASCII.GetBytes(input);
        }

        int index = bytes.Length;
        Array.Resize(ref bytes, index + (cr ? 1 : 0) + (lf ? 1 : 0));
        if (cr) bytes[index++] = 0x0D;
        if (lf) bytes[index] = 0x0A;
        return bytes;
    }

    private static string Display(byte[] bytes, bool hex) => hex
        ? BitConverter.ToString(bytes).Replace('-', ' ')
        : Encoding.ASCII.GetString(bytes).Replace("\r", @"\r").Replace("\n", @"\n");

    private void OnDataReceived(byte[] data)
    {
        if (_closed) return;
        _rxBytes += data.Length;
        OnPropertyChanged(nameof(RxText));
        Log("RX", Display(data, IsHex));
    }

    private void Log(string tag, string text)
    {
        if (_closed) return;
        if (Logs.Count >= 2000) Logs.RemoveAt(0);
        Logs.Add($"[{DateTime.Now:HH:mm:ss.fff}] [{tag}] {text}");
    }

    [RelayCommand]
    private void ClearLog()
    {
        Logs.Clear();
        _txBytes = _rxBytes = 0;
        OnPropertyChanged(nameof(TxText));
        OnPropertyChanged(nameof(RxText));
    }

    public void Dispose()
    {
        if (_closed) return;
        _closed = true;
        _modbus.Dispose();

        _session.DataReceived -= OnDataReceived;
        _session.Disconnected -= OnClientDisconnected;
        _session.ErrorOccurred -= OnClientError;
        _session.ServerClientConnected -= OnServerConnected;
        _session.ServerClientDisconnected -= OnServerDisconnected;
        _session.ServerErrorOccurred -= OnServerError;
        _session.DisconnectClient();
        _session.StopServer();
        
    }
}
