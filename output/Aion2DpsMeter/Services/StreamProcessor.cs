using System;
using System.Text;
using Aion2DpsMeter.Models;

namespace Aion2DpsMeter.Services
{
    /// <summary>
    /// 원본 Kotlin StreamProcessor를 C#으로 직역.
    /// 패킷 파싱 핵심 로직.
    /// </summary>
    public class StreamProcessor
    {
        private readonly DataStorage _dataStorage;
        private const int Mask = 0x0f;

        public struct VarIntOutput
        {
            public int Value;
            public int Length;
            public VarIntOutput(int value, int length) { Value = value; Length = length; }
        }

        public StreamProcessor(DataStorage dataStorage)
        {
            _dataStorage = dataStorage;
        }

        public void OnPacketReceived(byte[] packet)
        {
            var lenInfo = ReadVarInt(packet);
            if (packet.Length == lenInfo.Value)
            {
                var slice = Slice(packet, 0, packet.Length - 3);
                ParsePerfectPacket(slice);
                return;
            }
            if (packet.Length <= 3) return;

            if (lenInfo.Value > packet.Length)
            {
                ParseBrokenLengthPacket(packet);
                return;
            }
            if (lenInfo.Value <= 3)
            {
                OnPacketReceived(Slice(packet, 1, packet.Length - 1));
                return;
            }

            try
            {
                var inner = Slice(packet, 0, lenInfo.Value - 3);
                if (inner.Length != 3 && inner.Length > 0)
                    ParsePerfectPacket(inner);

                OnPacketReceived(Slice(packet, lenInfo.Value - 3, packet.Length - (lenInfo.Value - 3)));
            }
            catch { }
        }

        private void ParseBrokenLengthPacket(byte[] packet, bool flag = true)
        {
            if (packet.Length < 4) return;

            if (packet[2] != 0xff || packet[3] != 0xff)
            {
                int target = _dataStorage.GetCurrentBattleTarget();
                bool processed = false;

                if (target != 0)
                {
                    byte[] targetBytes = ConvertVarInt(target);
                    byte[] damageKeyword = Concat(new byte[] { 0x04, 0x38 }, targetBytes);
                    byte[] dotKeyword    = Concat(new byte[] { 0x05, 0x38 }, targetBytes);

                    int damageIdx = FindArrayIndex(packet, damageKeyword);
                    int dotIdx    = FindArrayIndex(packet, dotKeyword);

                    int idx = -1;
                    Action<byte[]> handler = null;

                    if (damageIdx > 0 && dotIdx > 0)
                    {
                        if (damageIdx < dotIdx) { idx = damageIdx; handler = ParsingDamage; }
                        else                    { idx = dotIdx;    handler = ParseDoTPacket; }
                    }
                    else if (damageIdx > 0) { idx = damageIdx; handler = ParsingDamage; }
                    else if (dotIdx > 0)    { idx = dotIdx;    handler = ParseDoTPacket; }

                    if (idx > 0 && handler != null)
                    {
                        var pli = ReadVarInt(packet, idx - 1);
                        if (pli.Length == 1)
                        {
                            int startIdx = idx - 1;
                            int endIdx   = idx - 1 + pli.Value - 3;
                            if (startIdx >= 0 && startIdx < endIdx && endIdx <= packet.Length)
                            {
                                handler(Slice(packet, startIdx, endIdx - startIdx));
                                processed = true;
                                if (endIdx < packet.Length)
                                    ParseBrokenLengthPacket(Slice(packet, endIdx, packet.Length - endIdx), false);
                            }
                        }
                    }
                }

                if (flag && !processed)
                    ParseNicknameFromBrokenLengthPacket(packet);
                return;
            }

            if (packet.Length > 10)
                OnPacketReceived(Slice(packet, 10, packet.Length - 10));
        }

        private void ParseNicknameFromBrokenLengthPacket(byte[] packet)
        {
            int originOffset = 0;
            while (originOffset < packet.Length)
            {
                var info = ReadVarInt(packet, originOffset);
                if (info.Length == -1) return;

                int innerOffset = originOffset + info.Length;
                if (innerOffset + 6 >= packet.Length) { originOffset++; continue; }

                // 패턴 1
                if (packet[innerOffset + 3] == 0x01 && packet[innerOffset + 4] == 0x07)
                {
                    int nameLen = packet[innerOffset + 5] & 0xff;
                    if (innerOffset + 6 + nameLen <= packet.Length)
                    {
                        string nick = Encoding.UTF8.GetString(packet, innerOffset + 6, nameLen);
                        if (HasPossibilityNickname(nick))
                            _dataStorage.AppendNickname(info.Value, nick);
                    }
                }

                // 패턴 2
                if (packet.Length > innerOffset + 3 && packet[innerOffset + 1] == 0x00)
                {
                    int nameLen = packet[innerOffset + 2] & 0xff;
                    if (packet.Length >= innerOffset + nameLen + 3 && nameLen != 0)
                    {
                        string nick = Encoding.UTF8.GetString(packet, innerOffset + 3, nameLen);
                        if (HasPossibilityNickname(nick))
                            _dataStorage.AppendNickname(info.Value, nick);
                    }
                }

                // 신규 패턴
                if (packet.Length > innerOffset + 5 &&
                    packet[innerOffset + 3] == 0x00 && packet[innerOffset + 4] == 0x07)
                {
                    int nameLen = packet[innerOffset + 5] & 0xff;
                    if (packet.Length > innerOffset + nameLen + 6)
                    {
                        string nick = Encoding.UTF8.GetString(packet, innerOffset + 6, nameLen);
                        if (HasPossibilityNickname(nick))
                            _dataStorage.AppendNickname(info.Value, nick);
                    }
                }

                originOffset++;
            }
        }

        private static bool HasPossibilityNickname(string nickname)
        {
            if (string.IsNullOrEmpty(nickname)) return false;
            foreach (char c in nickname)
            {
                bool isKorean  = c >= 0xAC00 && c <= 0xD7A3;
                bool isAlpha   = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
                bool isDigit   = c >= '0' && c <= '9';
                if (!isKorean && !isAlpha && !isDigit) return false;
            }
            bool allDigits = true;
            foreach (char c in nickname)
                if (c < '0' || c > '9') { allDigits = false; break; }
            if (allDigits) return false;
            if (nickname.Length == 1 && ((nickname[0] >= 'a' && nickname[0] <= 'z') || (nickname[0] >= 'A' && nickname[0] <= 'Z')))
                return false;
            return true;
        }

        private void ParsePerfectPacket(byte[] packet)
        {
            if (packet.Length < 3) return;
            TryParseOwnNickname(packet);
            if (TryParsingDamage(packet)) return;
            if (TryParsingNickname(packet)) return;
            if (TryParseSummonPacket(packet)) return;
            ParseDoTPacket(packet);
            TryParseRemainHp(packet);
        }

        private void ParseDoTPacket(byte[] packet)
        {
            int offset = 0;
            var pdp = new ParsedDamagePacket();
            pdp.SetDot(true);

            var pli = ReadVarInt(packet);
            if (pli.Length < 0) return;
            offset += pli.Length;

            if (offset + 1 >= packet.Length) return;
            if (packet[offset] != 0x05) return;
            if (packet[offset + 1] != 0x38) return;
            offset += 2;
            if (offset >= packet.Length) return;

            var targetInfo = ReadVarInt(packet, offset);
            if (targetInfo.Length < 0) return;
            offset += targetInfo.Length;
            if (offset >= packet.Length) return;
            pdp.SetTargetId(targetInfo.Value);

            offset += 1;
            if (offset >= packet.Length) return;

            var actorInfo = ReadVarInt(packet, offset);
            if (actorInfo.Length < 0) return;
            if (actorInfo.Value == targetInfo.Value) return;
            offset += actorInfo.Length;
            if (offset >= packet.Length) return;
            pdp.SetActorId(actorInfo.Value);

            var unknownInfo = ReadVarInt(packet, offset);
            if (unknownInfo.Length < 0) return;
            offset += unknownInfo.Length;

            if (offset + 4 > packet.Length) return;
            int skillCode = (int)((uint)ParseUInt32Le(packet, offset) / 100);
            offset += 4;
            if (offset >= packet.Length) return;
            pdp.SetSkillCode(skillCode);

            var damageInfo = ReadVarInt(packet, offset);
            if (damageInfo.Length < 0) return;
            pdp.SetDamage(damageInfo.Value);

            if (pdp.GetActorId() != pdp.GetTargetId())
                _dataStorage.AppendDamage(pdp);
        }

        private bool TryParsingNickname(byte[] packet)
        {
            int offset = 0;
            var pli = ReadVarInt(packet);
            if (pli.Length < 0) return false;
            offset += pli.Length;

            if (offset + 1 >= packet.Length) return false;
            if (packet[offset] != 0x04) return false;
            if (packet[offset + 1] != 0x8d) return false;
            offset = 10;

            if (offset >= packet.Length) return false;

            var playerInfo = ReadVarInt(packet, offset);
            if (playerInfo.Length <= 0) return false;
            offset += playerInfo.Length;

            if (offset >= packet.Length) return false;

            int nicknameLength = packet[offset];
            if (nicknameLength < 0 || nicknameLength > 72) return false;
            if (nicknameLength + offset > packet.Length) return false;

            string nickname = Encoding.UTF8.GetString(packet, offset + 1, nicknameLength);
            _dataStorage.AppendNickname(playerInfo.Value, nickname);
            return true;
        }

        private bool TryParsingDamage(byte[] packet)
        {
            if (packet[0] == 0x20) return false;
            int offset = 0;

            var pli = ReadVarInt(packet);
            if (pli.Length < 0) return false;
            var pdp = new ParsedDamagePacket();
            offset += pli.Length;

            if (offset >= packet.Length) return false;
            if (packet[offset] != 0x04) return false;
            if (offset + 1 >= packet.Length) return false;
            if (packet[offset + 1] != 0x38) return false;
            offset += 2;
            if (offset >= packet.Length) return false;

            var targetInfo = ReadVarInt(packet, offset);
            if (targetInfo.Length < 0) return false;
            pdp.SetTargetId(targetInfo.Value);
            offset += targetInfo.Length;
            if (offset >= packet.Length) return false;

            var switchInfo = ReadVarInt(packet, offset);
            if (switchInfo.Length < 0) return false;
            pdp.SetSwitchVariable(switchInfo.Value);
            offset += switchInfo.Length;
            if (offset >= packet.Length) return false;

            var flagInfo = ReadVarInt(packet, offset);
            if (flagInfo.Length < 0) return false;
            pdp.SetFlag(flagInfo.Value);
            offset += flagInfo.Length;
            if (offset >= packet.Length) return false;

            var actorInfo = ReadVarInt(packet, offset);
            if (actorInfo.Length < 0) return false;
            pdp.SetActorId(actorInfo.Value);
            offset += actorInfo.Length;
            if (offset >= packet.Length) return false;

            if (offset + 5 >= packet.Length) return false;

            int temp = offset;
            int skillCode = ParseUInt32Le(packet, offset);
            pdp.SetSkillCode(skillCode);
            offset = temp + 5;

            var typeInfo = ReadVarInt(packet, offset);
            if (typeInfo.Length < 0) return false;
            pdp.SetType(typeInfo.Value);
            offset += typeInfo.Length;
            if (offset >= packet.Length) return false;

            int andResult = switchInfo.Value & Mask;
            int start = offset;
            int tempV;
            switch (andResult)
            {
                case 4: tempV = 8;  break;
                case 5: tempV = 12; break;
                case 6: tempV = 10; break;
                case 7: tempV = 14; break;
                default: return false;
            }
            if (start + tempV > packet.Length) return false;
            pdp.SetSpecials(ParseSpecialDamageFlags(Slice(packet, start, tempV)));
            offset += tempV;

            if (offset >= packet.Length) return false;

            var unknownInfo = ReadVarInt(packet, offset);
            if (unknownInfo.Length < 0) return false;
            pdp.SetUnknown(unknownInfo.Value);
            offset += unknownInfo.Length;
            if (offset >= packet.Length) return false;

            var damageInfo = ReadVarInt(packet, offset);
            if (damageInfo.Length < 0) return false;
            pdp.SetDamage(damageInfo.Value);
            offset += damageInfo.Length;
            if (offset >= packet.Length) return false;

            var loopInfo = ReadVarInt(packet, offset);
            if (loopInfo.Length < 0) return false;
            pdp.SetLoop(loopInfo.Value);

            if (pdp.GetActorId() != pdp.GetTargetId())
            {
                if (pdp.GetDamage() < 10000000)
                    _dataStorage.AppendDamage(pdp);
            }
            return true;
        }

        // ParsingDamage as Action<byte[]> delegate target (called from broken packet handler)
        private void ParsingDamage(byte[] packet) { TryParsingDamage(packet); }

        private bool TryParseSummonPacket(byte[] packet)
        {
            int offset = 0;
            var pli = ReadVarInt(packet);
            if (pli.Length < 0) return false;
            offset += pli.Length;

            if (offset + 1 >= packet.Length) return false;
            if (packet[offset] != 0x40) return false;
            if (packet[offset + 1] != 0x36) return false;
            offset += 2;

            var summonInfo = ReadVarInt(packet, offset);
            if (summonInfo.Length < 0) return false;
            offset += summonInfo.Length + 28;

            if (packet.Length > offset)
            {
                var mobInfo = ReadVarInt(packet, offset);
                if (mobInfo.Length < 0) return false;
                offset += mobInfo.Length;
                if (packet.Length > offset)
                {
                    var mobInfo2 = ReadVarInt(packet, offset);
                    if (mobInfo2.Length < 0) return false;
                    if (mobInfo.Value == mobInfo2.Value)
                        _dataStorage.AppendMob(summonInfo.Value, mobInfo.Value);
                }
            }

            int keyIdx = FindArrayIndex(packet, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff);
            if (keyIdx == -1) return false;
            byte[] afterPacket = Slice(packet, keyIdx + 8, packet.Length - (keyIdx + 8));

            int opcodeIdx = FindArrayIndex(afterPacket, 0x07, 0x02, 0x06);
            if (opcodeIdx == -1) return false;
            offset = keyIdx + opcodeIdx + 11;

            if (offset + 2 > packet.Length) return false;
            int realActorId = ParseUInt16Le(packet, offset);

            _dataStorage.AppendSummon(realActorId, summonInfo.Value);
            return true;
        }

        // ── 자기 닉네임 파싱 (executor 식별, opcode 0x33 0x36) ───────────────────

        private bool TryParseOwnNickname(byte[] packet)
        {
            int offset = 0;
            var pli = ReadVarInt(packet);
            if (pli.Length < 0) return false;
            offset += pli.Length;

            if (offset + 1 >= packet.Length) return false;
            if (packet[offset] != 0x33) return false;
            if (packet[offset + 1] != 0x36) return false;
            offset += 2;

            if (offset >= packet.Length) return false;

            var userInfo = ReadVarInt(packet, offset);
            if (userInfo.Length < 0) return false;
            offset += userInfo.Length;

            if (offset >= packet.Length) return false;

            int lookAhead = Math.Min(10, packet.Length - offset);
            int splitterIdx = -1;
            for (int i = 0; i < lookAhead; i++)
                if (packet[offset + i] == 0x07) { splitterIdx = i; break; }
            if (splitterIdx == -1) return false;
            offset += splitterIdx + 1;

            var nameLenInfo = ReadVarInt(packet, offset);
            if (nameLenInfo.Length < 0) return false;
            if (nameLenInfo.Value > 71) return false;
            offset += nameLenInfo.Length;

            if (offset + nameLenInfo.Value > packet.Length) return false;

            string nickname = Encoding.UTF8.GetString(packet, offset, nameLenInfo.Value);
            if (!HasPossibilityNickname(nickname)) return false;

            _dataStorage.AppendNickname(userInfo.Value, nickname, isExecutor: true);
            offset += nameLenInfo.Value;

            if (offset + 2 <= packet.Length)
            {
                int server = (packet[offset] & 0xff) | ((packet[offset + 1] & 0xff) << 8);
                if (server > 0) _dataStorage.AppendServer(userInfo.Value, server);
            }

            return true;
        }

        // ── 몹 잔여 HP 파싱 (opcode 0x00 0x8d) ──────────────────────────────────

        private bool TryParseRemainHp(byte[] packet)
        {
            int offset = 0;
            var pli = ReadVarInt(packet);
            if (pli.Length < 0) return false;
            offset += pli.Length;

            if (offset + 1 >= packet.Length) return false;
            if (packet[offset] != 0x00) return false;
            if (packet[offset + 1] != 0x8d) return false;
            offset += 2;

            var mobIdInfo = ReadVarInt(packet, offset);
            if (mobIdInfo.Length < 0) return false;
            offset += mobIdInfo.Length;

            for (int i = 0; i < 3; i++)
            {
                var vi = ReadVarInt(packet, offset);
                if (vi.Length < 0) return true;
                offset += vi.Length;
            }

            if (offset + 4 > packet.Length) return true;
            int mobHp = ParseUInt32Le(packet, offset);
            _dataStorage.SetMobHp(mobIdInfo.Value, mobHp);
            return true;
        }

        // ─── 헬퍼 메서드 ───────────────────────────────────────────────────────────

        public static VarIntOutput ReadVarInt(byte[] bytes, int offset = 0)
        {
            int value = 0, shift = 0, count = 0;
            while (true)
            {
                if (offset + count >= bytes.Length)
                    return new VarIntOutput(-1, -1);
                int byteVal = bytes[offset + count] & 0xff;
                count++;
                value |= (byteVal & 0x7F) << shift;
                if ((byteVal & 0x80) == 0)
                    return new VarIntOutput(value, count);
                shift += 7;
                if (shift >= 32)
                    return new VarIntOutput(-1, -1);
            }
        }

        public static byte[] ConvertVarInt(int value)
        {
            var bytes = new System.Collections.Generic.List<byte>();
            int num = value;
            while (num > 0x7F)
            {
                bytes.Add((byte)((num & 0x7F) | 0x80));
                // .NET 4.8: >>> 미지원 → (int)((uint)n >> 7)
                num = (int)((uint)num >> 7);
            }
            bytes.Add((byte)num);
            return bytes.ToArray();
        }

        private static SpecialDamage ParseSpecialDamageFlags(byte[] packet)
        {
            if (packet.Length == 8) return SpecialDamage.None;
            if (packet.Length < 10) return SpecialDamage.None;

            int flagByte = packet[0] & 0xFF;
            SpecialDamage result = SpecialDamage.None;
            if ((flagByte & 0x01) != 0) result |= SpecialDamage.Back;
            if ((flagByte & 0x02) != 0) result |= SpecialDamage.Unknown;
            if ((flagByte & 0x04) != 0) result |= SpecialDamage.Parry;
            if ((flagByte & 0x08) != 0) result |= SpecialDamage.Perfect;
            if ((flagByte & 0x10) != 0) result |= SpecialDamage.Double;
            if ((flagByte & 0x20) != 0) result |= SpecialDamage.Endure;
            if ((flagByte & 0x40) != 0) result |= SpecialDamage.Unknown4;
            if ((flagByte & 0x80) != 0) result |= SpecialDamage.PowerShard;
            return result;
        }

        private static int ParseUInt16Le(byte[] p, int offset = 0)
        {
            return (p[offset] & 0xff) | ((p[offset + 1] & 0xff) << 8);
        }

        private static int ParseUInt32Le(byte[] p, int offset = 0)
        {
            return (p[offset] & 0xFF) |
                   ((p[offset + 1] & 0xFF) << 8) |
                   ((p[offset + 2] & 0xFF) << 16) |
                   ((p[offset + 3] & 0xFF) << 24);
        }

        private static int FindArrayIndex(byte[] data, byte[] pattern)
        {
            if (pattern.Length == 0) return 0;
            int[] lps = new int[pattern.Length];
            int len = 0;
            for (int i = 1; i < pattern.Length; )
            {
                if (pattern[i] == pattern[len]) { lps[i++] = ++len; }
                else if (len != 0) { len = lps[len - 1]; }
                else { lps[i++] = 0; }
            }
            int di = 0, pi = 0;
            while (di < data.Length)
            {
                if (data[di] == pattern[pi]) { di++; pi++; if (pi == pattern.Length) return di - pi; }
                else if (pi > 0) { pi = lps[pi - 1]; }
                else { di++; }
            }
            return -1;
        }

        private static int FindArrayIndex(byte[] data, params int[] patternInts)
        {
            byte[] p = new byte[patternInts.Length];
            for (int i = 0; i < patternInts.Length; i++) p[i] = (byte)patternInts[i];
            return FindArrayIndex(data, p);
        }

        private static byte[] Slice(byte[] src, int start, int length)
        {
            if (length <= 0) return new byte[0];
            byte[] result = new byte[length];
            Array.Copy(src, start, result, 0, length);
            return result;
        }

        private static byte[] Concat(byte[] a, byte[] b)
        {
            byte[] r = new byte[a.Length + b.Length];
            Array.Copy(a, 0, r, 0, a.Length);
            Array.Copy(b, 0, r, a.Length, b.Length);
            return r;
        }
    }
}
