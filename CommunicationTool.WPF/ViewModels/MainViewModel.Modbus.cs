using System;
using System.Net;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunicationTool.WPF.Services;

namespace CommunicationTool.WPF.ViewModels;

public partial class MainViewModel
{
    private readonly ModbusService _modbus = new();
    private bool _mbBusy;
    [ObservableProperty] private string mbIp = "127.0.0.1";
    [ObservableProperty] private int mbPort = 1502;
    [ObservableProperty] private int mbUnit = 1;
    [ObservableProperty] private int mbFunctionIndex = 2;
    [ObservableProperty] private int mbAddress = 0;
    [ObservableProperty] private int mbQuantity = 1;
    [ObservableProperty] private int mbValue = 0;
    [ObservableProperty] private string mbStatus = "Disconnected";
    [ObservableProperty] private string mbLamp = "Off";

    public bool MbCanConnect => !_mbBusy && !_modbus.Connected;
    public bool MbReady => !_mbBusy && _modbus.Connected;
    public bool MbRead => MbFunctionIndex is >= 0 and <= 3;
    public bool MbWrite => MbFunctionIndex is 4 or 5;

    partial void OnMbFunctionIndexChanged(int value)
    {
        OnPropertyChanged(nameof(MbRead));
        OnPropertyChanged(nameof(MbWrite));
    }

    private void SetMb(bool busy, string status, string lamp)
    {
        _mbBusy = busy;
        MbStatus = status;
        MbLamp = lamp;
        OnPropertyChanged(nameof(MbCanConnect));
        OnPropertyChanged(nameof(MbReady));
    }

    [RelayCommand]
    private async Task MbConnectAsync()
    {
        if (_closed || !MbCanConnect) return;
        if (!IPAddress.TryParse(MbIp.Trim(), out var ip) || MbPort is < 1 or > 65535)
        {
            Log("MB ERR", "IP 또는 포트를 확인하세요.");
            return;
        }
        int port = MbPort;
        SetMb(true, "Connecting", "Warning");
        try
        {
            await _modbus.ConnectAsync(ip, port);
            if (_closed) return;
            SetMb(false, "TCP Connected", "Normal");
            Log("MB", $"TCP connected: {ip}:{port}");
        }
        catch (Exception ex)
        {
            if (_closed) return;
            SetMb(false, "Disconnected", "Alarm");
            Log("MB ERR", ex is OperationCanceledException ? "연결 시간 초과" : ex.Message);
        }
    }

    [RelayCommand]
    private void MbDisconnect()
    {
        if (!MbReady) return;
        _modbus.Disconnect();
        SetMb(false, "Disconnected", "Off");
        Log("MB", "Disconnected");
    }

    [RelayCommand]
    private async Task MbExecuteAsync()
    {
        if (_closed || !MbReady) return;
        int fc = MbFunctionIndex + 1;
        int qty = MbRead ? MbQuantity : 1;
        int value = MbWrite ? MbValue : 0;
        if (fc is < 1 or > 6 || MbUnit is < 0 or > 255 ||
            MbAddress is < 0 or > 65535 || qty < 1 || qty > (fc <= 2 ? 2000 : 125) ||
            MbAddress + qty > 65536 || value is < 0 or > 65535 || (fc == 5 && value > 1))
        {
            Log("MB ERR", "주소와 수량을 확인하세요. FC01/02 최대 2000, FC03/04 최대 125, FC05 값은 0 또는 1입니다.");
            return;
        }
        var unit = (byte)MbUnit;
        var address = (ushort)MbAddress;
        string info = $"FC{fc:00} Unit={unit} Address={address}";
        SetMb(true, "Requesting", "Warning");
        Log("MB TX", info + (fc <= 4 ? $" Qty={qty}" : $" Value={value}"));
        try
        {
            string result;
            try
            {
                result = await _modbus.ExecuteAsync(fc, unit, address, (ushort)qty, (ushort)value);
            }
            finally
            {
                // await 이후 WPF UI 스레드에서 로그 목록을 변경한다.
                if (!_closed)
                    foreach (var frame in _modbus.Frames)
                        Log(frame.Tag, frame.Hex);
            }
            if (_closed) return;
            Log("MB RX", $"{info} → {result}");
            SetMb(false, "Connected", "Normal");
        }
        catch (Exception ex)
        {
            if (_closed) return;
            _modbus.Disconnect();
            SetMb(false, "Disconnected", "Alarm");
            Log("MB ERR", ex.Message + " / 연결을 다시 시도하세요.");
        }
    }
}
