using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using NModbus;
using NModbus.Device;
using System.Collections.Generic;

namespace CommunicationTool.WPF.Services;

// 일반 TCP 세션과 별도 소켓 사용. ViewModel에서 요청을 한 번에 하나만 허용한다.
public sealed class ModbusService : IDisposable
{
    // 한 요청씩 실행하고 완료 직후 UI에서 목록을 읽는다.
    private readonly List<(string Tag, string Hex)> _frames = new();
    public IReadOnlyList<(string Tag, string Hex)> Frames => _frames;
    private HexStreamResource? _trace;
    private TcpClient? _client;
    private IModbusMaster? _master;
    public bool Connected => _master != null;

    public async Task ConnectAsync(IPAddress ip, int port)
    {
        if (_client != null) throw new InvalidOperationException("이미 연결 중입니다.");
        var client = new TcpClient(ip.AddressFamily);
        _client = client;
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            await client.ConnectAsync(ip, port, timeout.Token);
            if (_client != client) throw new OperationCanceledException();
            var factory = new ModbusFactory();
            _trace = new HexStreamResource(client, (tag, hex) => _frames.Add((tag, hex)));
            _master = new ModbusIpMaster(factory.CreateIpTransport(_trace));
            _master.Transport.Retries = 0;
            _master.Transport.ReadTimeout = 3000;
            _master.Transport.WriteTimeout = 3000;
        }
        catch
        {
            if (_client == client) Disconnect();
            throw;
        }
    }

    public async Task<string> ExecuteAsync(int fc, byte unit, ushort addr, ushort qty, ushort value)
    {
        _frames.Clear();
        var trace = _trace;
        var master = _master ?? throw new InvalidOperationException("먼저 연결하세요.");
        // 동기 소켓의 읽기/쓰기 제한 시간을 쓰되 UI 스레드는 차단하지 않는다.
        try
        {
            return await Task.Run(() =>
            {
                switch (fc)
                {
                    case 1: return string.Join(", ", master.ReadCoils(unit, addr, qty));
                    case 2: return string.Join(", ", master.ReadInputs(unit, addr, qty));
                    case 3: return string.Join(", ", master.ReadHoldingRegisters(unit, addr, qty));
                    case 4: return string.Join(", ", master.ReadInputRegisters(unit, addr, qty));
                    case 5:
                        if (value > 1) throw new ArgumentOutOfRangeException(nameof(value));
                        master.WriteSingleCoil(unit, addr, value == 1);
                        return $"Coil[{addr}] = {value} OK";
                    case 6:
                        master.WriteSingleRegister(unit, addr, value);
                        return $"Holding[{addr}] = {value} OK";
                    default: throw new ArgumentOutOfRangeException(nameof(fc));
                }
            });
        }
        finally
        {
            trace?.FlushPartial();
        }
    }

    public void Disconnect()
    {
        var client = _client;
        var master = _master;
        _trace = null;
        _master = null;
        _client = null;
        try { client?.Dispose(); }
        finally { master?.Dispose(); }
    }
    public void Dispose() => Disconnect();
}
