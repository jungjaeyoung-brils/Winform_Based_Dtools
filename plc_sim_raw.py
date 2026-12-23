"""Local Modbus TCP memory simulator. Python 3.8+, no packages."""
import socketserver
import struct

coils = [False] * 256
inputs = [True, False, True] + [False] * 253
holding = [1234, 5678] + [0] * 254
analog = [250, 750] + [0] * 254

def answer(unit, pdu):
    fc = pdu[0]
    def error(code):
        return bytes((fc | 128, code))
    if unit != 1:
        return error(11)
    if fc not in range(1, 7):
        return error(1)
    if len(pdu) != 5:
        return error(3)
    addr, n = struct.unpack('>HH', pdu[1:])
    if fc <= 4 and not 1 <= n <= (2000 if fc <= 2 else 125):
        return error(3)
    if addr + (n if fc <= 4 else 1) > 256:
        return error(2)
    if fc <= 2:
        data = bytearray((n + 7)//8)
        for i, bit in enumerate((coils if fc == 1 else inputs)[addr:addr+n]):
            if bit:
                data[i//8] |= 1 << (i % 8)
    elif fc <= 4:
        data = struct.pack('>' + 'H'*n, *(holding if fc == 3 else analog)[addr:addr+n])
    else:
        if fc == 5:
            if n not in (0, 0xff00):
                return error(3)
            coils[addr] = bool(n)
        else:
            holding[addr] = n
        return pdu
    return bytes((fc, len(data))) + data

class Handler(socketserver.StreamRequestHandler):
    def handle(self):
        try:
            while True:
                header = self.rfile.read(7)
                if len(header) != 7:
                    return
                tid, protocol, size, unit = struct.unpack('>HHHB', header)
                if protocol or not 2 <= size <= 254:
                    return
                pdu = self.rfile.read(size - 1)
                if len(pdu) != size - 1:
                    return
                reply = answer(unit, pdu)
                response = struct.pack('>HHHB', tid, 0, 1 + len(reply), unit) + reply
                print('[PLC RX]', (header+pdu).hex(' ').upper(), flush=True)
                self.wfile.write(response)
                print('[PLC TX]', response.hex(' ').upper(), flush=True)
        except ConnectionError:
            return

if __name__ == '__main__':
    with socketserver.ThreadingTCPServer(('127.0.0.1', 1502), Handler) as server:
        server.daemon_threads = True
        print('127.0.0.1:1502 | Unit 1 | Holding[0] = 1234 | Ctrl+C to stop', flush=True)
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass
