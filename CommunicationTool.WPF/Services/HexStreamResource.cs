using System;
using System.Collections.Generic;
using System.Net.Sockets;
using NModbus.IO;

namespace CommunicationTool.WPF.Services;

// NModbus가 이미 읽고 쓴 범위만 복사한다. 소켓에 추가 Read를 호출하지 않는다.
internal sealed class HexStreamResource : IStreamResource
{
    private readonly TcpClientAdapter _inner;
    private readonly Action<string, string> _log;
    private readonly List<byte> _rx = new();

    public HexStreamResource(TcpClient client, Action<string, string> log)
    {
        _inner = new TcpClientAdapter(client);
        _log = log;
    }

    public int InfiniteTimeout => _inner.InfiniteTimeout;
    public int ReadTimeout { get => _inner.ReadTimeout; set => _inner.ReadTimeout = value; }
    public int WriteTimeout { get => _inner.WriteTimeout; set => _inner.WriteTimeout = value; }
    public void DiscardInBuffer() => _inner.DiscardInBuffer();
    public void Dispose() => _inner.Dispose();

    public void Write(byte[] buffer, int offset, int count)
    {
        _inner.Write(buffer, offset, count);
        _log("RAW TX", BitConverter.ToString(buffer, offset, count).Replace('-', ' '));
    }

    public int Read(byte[] buffer, int offset, int count)
    {
        int n = _inner.Read(buffer, offset, count);
        for (int i = 0; i < n; i++) _rx.Add(buffer[offset + i]);
        while (_rx.Count >= 6)
        {
            int length = (_rx[4] << 8) | _rx[5]; // Unit ID + PDU
            int total = 6 + length;
            if (_rx.Count < total) break;
            byte[] frame = _rx.GetRange(0, total).ToArray();
            _rx.RemoveRange(0, total);
            _log("RAW RX", BitConverter.ToString(frame).Replace('-', ' '));
        }
        return n;
    }

    public void FlushPartial()
    {
        if (_rx.Count == 0) return;
        _log("RAW RX PARTIAL", BitConverter.ToString(_rx.ToArray()).Replace('-', ' '));
        _rx.Clear();
    }
}
