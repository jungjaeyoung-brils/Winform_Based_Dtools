WPF Modbus TCP 실습
1. CommunicationTool.WPF에 NModbus 3.0.83을 설치한다.
2. 기존 MainWindow.xaml은 백업 후 교체한다. 직접 편집한 경우 Modbus TCP TabItem 전체만 옮긴다.
3. Services/ModbusService.cs와 ViewModels/MainViewModel.Modbus.cs를 같은 경로에 추가한다.
4. 기존 MainViewModel.cs의 Dispose()에서 _closed = true; 바로 아래에 _modbus.Dispose(); 를 추가한다.
   기존 partial MainViewModel과 Log(string, string)을 사용한다. MainWindow.xaml.cs의 스크롤 수정은 유지한다.
5. 압축 해제 폴더에서 py -3 plc_sim.py 실행. Python 3.8 이상. Windows에서 py가 없으면 python plc_sim.py 사용.
6. WPF Modbus TCP 탭에서 127.0.0.1 포트 1502, Unit 1로 연결한다.
   주소는 0부터 255까지. FC03 주소 0 수량 1은 1234, FC06 값 4321 저장 후 FC03으로 확인.
   FC05 값 1 또는 0을 쓰고 FC01로 조회한다. FC02와 FC04는 고정된 입력 데이터다.
   모의 메모리는 재시작 시 초기화한다. 종료는 Ctrl+C. 실제 PLC 제어 로직이나 래더 실행은 포함하지 않는다.
일반 TCP 연결은 기존 세션을 사용한다. 하단 상태와 바이트는 일반 TCP 전용이다.
Modbus 상태는 탭 내부에 표시하며 오류가 발생해 연결이 닫히면 다시 연결한다.
시험용 쓰기는 로컬 시뮬레이터에만 사용한다.
