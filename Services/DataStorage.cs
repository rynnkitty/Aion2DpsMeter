using System.Collections.Generic;
using System.Text;
using Aion2DpsMeter.Models;

namespace Aion2DpsMeter.Services
{
    public class DataStorage
    {
        private readonly object _lock = new object();

        // byTargetStorage: targetId -> sorted list of packets
        private readonly Dictionary<int, SortedSet<ParsedDamagePacket>> _byTargetStorage
            = new Dictionary<int, SortedSet<ParsedDamagePacket>>();

        // byActorStorage: actorId -> sorted list of packets
        private readonly Dictionary<int, SortedSet<ParsedDamagePacket>> _byActorStorage
            = new Dictionary<int, SortedSet<ParsedDamagePacket>>();

        private readonly Dictionary<int, string> _nicknameStorage = new Dictionary<int, string>();
        private readonly Dictionary<int, int>    _summonStorage   = new Dictionary<int, int>();
        private readonly Dictionary<int, string> _mobCodeData     = new Dictionary<int, string>();
        private readonly Dictionary<int, int>    _mobStorage      = new Dictionary<int, int>();
        private int _currentTarget;

        private static SortedSet<ParsedDamagePacket> MakeSet()
        {
            return new SortedSet<ParsedDamagePacket>(Comparer<ParsedDamagePacket>.Create(
                (a, b) => a.CompareTo(b)));
        }

        public void AppendDamage(ParsedDamagePacket pdp)
        {
            lock (_lock)
            {
                if (!_byActorStorage.ContainsKey(pdp.GetActorId()))
                    _byActorStorage[pdp.GetActorId()] = MakeSet();
                _byActorStorage[pdp.GetActorId()].Add(pdp);

                if (!_byTargetStorage.ContainsKey(pdp.GetTargetId()))
                    _byTargetStorage[pdp.GetTargetId()] = MakeSet();
                _byTargetStorage[pdp.GetTargetId()].Add(pdp);
            }
        }

        public void SetCurrentTarget(int targetId) { _currentTarget = targetId; }
        public int  GetCurrentTarget()             => _currentTarget;

        public void AppendMob(int mid, int code)
        {
            lock (_lock) { _mobStorage[mid] = code; }
        }

        public void AppendMobCode(int code, string name)
        {
            lock (_lock) { _mobCodeData[code] = name; }
        }

        public void AppendSummon(int summoner, int summon)
        {
            lock (_lock) { _summonStorage[summon] = summoner; }
        }

        /// <summary>
        /// 원본 버그 유지: 2바이트 UTF-8 닉네임이 기존보다 짧으면 등록 거부
        /// TODO: 이 로직은 취약하며 올바른 닉네임을 걸러낼 수 있음
        /// </summary>
        public void AppendNickname(int uid, string nickname)
        {
            lock (_lock)
            {
                if (_nicknameStorage.TryGetValue(uid, out string existing))
                {
                    if (existing == nickname) return;
                    byte[] newBytes = Encoding.UTF8.GetBytes(nickname);
                    byte[] oldBytes = Encoding.UTF8.GetBytes(existing);
                    if (newBytes.Length == 2 && newBytes.Length < oldBytes.Length)
                        return;
                }
                _nicknameStorage[uid] = nickname;
            }
        }

        public void FlushDamageStorage()
        {
            lock (_lock)
            {
                _byActorStorage.Clear();
                _byTargetStorage.Clear();
                _summonStorage.Clear();
            }
        }

        public Dictionary<int, SortedSet<ParsedDamagePacket>> GetBossModeData()
        {
            lock (_lock)
            {
                return new Dictionary<int, SortedSet<ParsedDamagePacket>>(_byTargetStorage);
            }
        }

        public Dictionary<int, string> GetNickname()
        {
            lock (_lock) { return new Dictionary<int, string>(_nicknameStorage); }
        }

        public Dictionary<int, int> GetSummonData()
        {
            lock (_lock) { return new Dictionary<int, int>(_summonStorage); }
        }

        public Dictionary<int, string> GetMobCodeData()
        {
            lock (_lock) { return new Dictionary<int, string>(_mobCodeData); }
        }

        public Dictionary<int, int> GetMobData()
        {
            lock (_lock) { return new Dictionary<int, int>(_mobStorage); }
        }
    }
}
