using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using SharpPcap;
using SharpPcap.LibPcap;
using PacketDotNet;

namespace Aion2DpsMeter.Services
{
    /// <summary>
    /// SharpPcap 4.5.0 호환 패킷 캡처 서비스.
    /// 원본 Kotlin PcapCapturer 번역 — exitProcess 대신 OnError 이벤트 사용.
    /// </summary>
    public class PacketCaptureService
    {
        private readonly AppConfig _config;
        private readonly StreamAssembler _assembler;
        private LibPcapLiveDevice _device;
        private CancellationTokenSource _cts;

        /// <summary>네트워크 오류 시 UI에 표시할 이벤트 (원본 exitProcess 대체)</summary>
        public event Action<string> OnError;

        public PacketCaptureService(AppConfig config, StreamAssembler assembler)
        {
            _config = config;
            _assembler = assembler;
        }

        public void Start()
        {
            _cts = new CancellationTokenSource();
            var thread = new Thread(CaptureLoop) { IsBackground = true, Name = "PacketCapture" };
            thread.Start();
        }

        public void Stop()
        {
            _cts?.Cancel();
            try { _device?.StopCapture(); } catch { }
            try { _device?.Close(); } catch { }
        }

        private void CaptureLoop()
        {
            try
            {
                // 로컬 IP 탐지 (원본과 동일 트릭)
                string localIp;
                using (var sock = new UdpClient())
                {
                    sock.Connect("8.8.8.8", 10002);
                    localIp = ((IPEndPoint)sock.Client.LocalEndPoint).Address.ToString();
                }

                // 로컬 IP에 맞는 디바이스 탐색 (SharpPcap 4.x API)
                LibPcapLiveDevice targetDevice = null;
                var devices = CaptureDeviceList.Instance;
                foreach (var dev in devices)
                {
                    var pcapDev = dev as LibPcapLiveDevice;
                    if (pcapDev == null) continue;
                    foreach (var addr in pcapDev.Addresses)
                    {
                        string addrStr = addr.Addr?.ipAddress?.ToString();
                        if (addrStr == localIp)
                        {
                            targetDevice = pcapDev;
                            break;
                        }
                    }
                    if (targetDevice != null) break;
                }

                if (targetDevice == null)
                {
                    OnError?.Invoke("네트워크 디바이스를 찾을 수 없습니다.\nWinPcap/Npcap이 설치되어 있는지 확인하세요.");
                    return;
                }

                _device = targetDevice;
                // SharpPcap 4.x: Open(DeviceMode, readTimeout)
                _device.Open(DeviceMode.Promiscuous, _config.Timeout * 1000);

                string filter = string.Format("src net {0} and port {1}", _config.ServerIp, _config.ServerPort);
                _device.Filter = filter;

                _device.OnPacketArrival += new PacketArrivalEventHandler(OnPacketArrival);
                _device.StartCapture();

                // 캡처 스레드가 멈출 때까지 대기
                while (!_cts.Token.IsCancellationRequested)
                    Thread.Sleep(100);

                _device.StopCapture();
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                OnError?.Invoke("패킷 캡처 오류:\n" + ex.Message);
            }
        }

        // SharpPcap 4.x: CaptureEventArgs (not PacketCapture)
        private void OnPacketArrival(object sender, CaptureEventArgs e)
        {
            try
            {
                var rawCapture = e.Packet;
                var packet = Packet.ParsePacket(rawCapture.LinkLayerType, rawCapture.Data);
                var tcpPacket = packet.Extract(typeof(TcpPacket)) as TcpPacket;
                if (tcpPacket?.PayloadData != null && tcpPacket.PayloadData.Length > 0)
                    _assembler.ProcessChunk(tcpPacket.PayloadData);
            }
            catch { }
        }
    }
}
