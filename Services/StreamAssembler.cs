using Aion2DpsMeter.Utils;

namespace Aion2DpsMeter.Services
{
    /// <summary>
    /// 원본 Kotlin StreamAssembler 직역 (async 제거, 동기 ProcessChunk).
    /// 마법 패킷 [0x06, 0x00, 0x36] 경계로 패킷을 분리한다.
    /// </summary>
    public class StreamAssembler
    {
        private readonly StreamProcessor _processor;
        private readonly PacketAccumulator _buffer = new PacketAccumulator();
        private static readonly byte[] MagicPacket = { 0x06, 0x00, 0x36 };

        public StreamAssembler(StreamProcessor processor)
        {
            _processor = processor;
        }

        public void ProcessChunk(byte[] chunk)
        {
            _buffer.Append(chunk);

            while (true)
            {
                int suffixIndex = _buffer.IndexOf(MagicPacket);
                if (suffixIndex == -1) break;

                int cutPoint = suffixIndex + MagicPacket.Length;
                byte[] fullPacket = _buffer.GetRange(0, cutPoint);

                if (fullPacket.Length > 0)
                    _processor.OnPacketReceived(fullPacket);

                _buffer.DiscardBytes(cutPoint);
            }
        }
    }
}
