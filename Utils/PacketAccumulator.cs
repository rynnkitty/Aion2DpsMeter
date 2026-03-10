using System;
using System.IO;

namespace Aion2DpsMeter.Utils
{
    public class PacketAccumulator
    {
        private readonly MemoryStream _buffer = new MemoryStream();
        private const int MaxBufferSize  = 2 * 1024 * 1024;
        private const int WarnBufferSize = 1024 * 1024;
        private readonly object _lock = new object();

        public void Append(byte[] data)
        {
            lock (_lock)
            {
                if (_buffer.Length > MaxBufferSize)
                {
                    _buffer.SetLength(0);
                    _buffer.Position = 0;
                }
                _buffer.Seek(0, SeekOrigin.End);
                _buffer.Write(data, 0, data.Length);
            }
        }

        public int IndexOf(byte[] target)
        {
            lock (_lock)
            {
                byte[] all = _buffer.ToArray();
                if (all.Length < target.Length) return -1;
                for (int i = 0; i <= all.Length - target.Length; i++)
                {
                    bool match = true;
                    for (int j = 0; j < target.Length; j++)
                    {
                        if (all[i + j] != target[j]) { match = false; break; }
                    }
                    if (match) return i;
                }
                return -1;
            }
        }

        public byte[] GetRange(int start, int endExclusive)
        {
            lock (_lock)
            {
                byte[] all = _buffer.ToArray();
                if (start < 0 || endExclusive > all.Length || start > endExclusive)
                    return new byte[0];
                byte[] result = new byte[endExclusive - start];
                Array.Copy(all, start, result, 0, result.Length);
                return result;
            }
        }

        public void DiscardBytes(int length)
        {
            lock (_lock)
            {
                byte[] all = _buffer.ToArray();
                _buffer.SetLength(0);
                _buffer.Position = 0;
                if (length < all.Length)
                    _buffer.Write(all, length, all.Length - length);
            }
        }
    }
}
