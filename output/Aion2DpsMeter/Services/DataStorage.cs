using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Aion2DpsMeter.Models;

namespace Aion2DpsMeter.Services
{
    public class DataStorage
    {
        private readonly object _lock = new object();

        // ── 패킷 저장소 ─────────────────────────────────────────────────────────
        private readonly Dictionary<int, SortedSet<ParsedDamagePacket>> _byTargetStorage
            = new Dictionary<int, SortedSet<ParsedDamagePacket>>();
        private readonly Dictionary<int, SortedSet<ParsedDamagePacket>> _byActorStorage
            = new Dictionary<int, SortedSet<ParsedDamagePacket>>();

        // ── 닉네임 / 소환수 / 몹 ────────────────────────────────────────────────
        private readonly Dictionary<int, string> _nicknameStorage = new Dictionary<int, string>();
        private readonly Dictionary<int, int>    _summonStorage   = new Dictionary<int, int>();
        private readonly Dictionary<int, string> _mobCodeData     = new Dictionary<int, string>();
        private readonly Dictionary<int, int>    _mobStorage      = new Dictionary<int, int>();  // mobId -> mobCode

        // ── 서버 정보 ────────────────────────────────────────────────────────────
        private readonly Dictionary<int, int> _serverStorage = new Dictionary<int, int>();

        // ── Executor (자기 자신) ─────────────────────────────────────────────────
        private int _executorId;

        // ── 전투 타이밍 ──────────────────────────────────────────────────────────
        private int  _currentBattleTarget = -1;
        private long _currentBattleStart  = 0;
        private long _currentBattleEnd    = 0;
        private readonly Dictionary<int, long> _recentlyEndedMobs = new Dictionary<int, long>();
        private const long BattleEndCooldownMs = 1000;

        // ── 허수아비 타임아웃 ────────────────────────────────────────────────────
        private readonly HashSet<int> _dummyMobCodes = new HashSet<int>();
        private long _lastDummyHitTime = 0;
        private const long DummyTimeoutMs = 5000;

        // ── 몹 HP ────────────────────────────────────────────────────────────────
        private readonly Dictionary<int, int> _mobHpStorage = new Dictionary<int, int>();

        // ── 배틀 로그 (최대 20개) ────────────────────────────────────────────────
        private readonly List<BattleLogEntry> _battleLogStorage = new List<BattleLogEntry>();
        private const int MaxBattleLogSize = 20;

        // ── 리셋 에포크 (HardReset 이전 패킷 무시용) ────────────────────────────
        private long _resetEpoch = 0;

        // =========================================================================
        // 에포크
        // =========================================================================
        public long GetEpoch() => Interlocked.Read(ref _resetEpoch);

        // =========================================================================
        // 패킷 저장소
        // =========================================================================
        private static SortedSet<ParsedDamagePacket> MakeSet()
        {
            return new SortedSet<ParsedDamagePacket>(
                Comparer<ParsedDamagePacket>.Create((a, b) => a.CompareTo(b)));
        }

        public void AppendDamage(ParsedDamagePacket pdp, long epoch = -1)
        {
            if (epoch >= 0 && epoch != GetEpoch()) return;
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

        public void FlushDamageStorage()
        {
            lock (_lock)
            {
                _byActorStorage.Clear();
                _byTargetStorage.Clear();
                _summonStorage.Clear();
                _currentBattleTarget = -1;
                _currentBattleStart  = 0;
                _currentBattleEnd    = 0;
                _lastDummyHitTime    = 0;
                _recentlyEndedMobs.Clear();
            }
        }

        public Dictionary<int, SortedSet<ParsedDamagePacket>> GetBossModeData()
        {
            lock (_lock)
                return new Dictionary<int, SortedSet<ParsedDamagePacket>>(_byTargetStorage);
        }

        // =========================================================================
        // 닉네임
        // =========================================================================
        public void AppendNickname(int uid, string nickname, bool isExecutor = false)
        {
            lock (_lock)
            {
                if (_nicknameStorage.TryGetValue(uid, out string existing))
                {
                    if (existing == nickname) { }
                    else
                    {
                        byte[] newBytes = Encoding.UTF8.GetBytes(nickname);
                        byte[] oldBytes = Encoding.UTF8.GetBytes(existing);
                        if (newBytes.Length == 2 && newBytes.Length < oldBytes.Length) return;
                        _nicknameStorage[uid] = nickname;
                    }
                }
                else
                {
                    _nicknameStorage[uid] = nickname;
                }

                if (isExecutor) SetExecutorId(uid);
            }
        }

        public Dictionary<int, string> GetNickname()
        {
            lock (_lock) return new Dictionary<int, string>(_nicknameStorage);
        }

        // =========================================================================
        // 소환수
        // =========================================================================
        public void AppendSummon(int summoner, int summon)
        {
            lock (_lock) { _summonStorage[summon] = summoner; }
        }

        public Dictionary<int, int> GetSummonData()
        {
            lock (_lock) return new Dictionary<int, int>(_summonStorage);
        }

        // =========================================================================
        // 몹
        // =========================================================================
        public void AppendMob(int mid, int code)
        {
            lock (_lock) { _mobStorage[mid] = code; }
        }

        public void AppendMobCode(int code, string name, bool isDummy = false)
        {
            lock (_lock)
            {
                _mobCodeData[code] = name;
                if (isDummy) _dummyMobCodes.Add(code);
            }
        }

        public Dictionary<int, string> GetMobCodeData()
        {
            lock (_lock) return new Dictionary<int, string>(_mobCodeData);
        }

        public Dictionary<int, int> GetMobData()
        {
            lock (_lock) return new Dictionary<int, int>(_mobStorage);
        }

        // =========================================================================
        // 서버
        // =========================================================================
        public void AppendServer(int uid, int server)
        {
            lock (_lock) { _serverStorage[uid] = server; }
        }

        public Dictionary<int, int> GetServerData()
        {
            lock (_lock) return new Dictionary<int, int>(_serverStorage);
        }

        // =========================================================================
        // Executor (자기 자신)
        // =========================================================================
        public void SetExecutorId(int uid)
        {
            lock (_lock) { _executorId = uid; }
        }

        public int GetExecutorId()
        {
            lock (_lock) return _executorId;
        }

        // =========================================================================
        // 전투 타이밍
        // =========================================================================
        public int  GetCurrentBattleTarget() { lock (_lock) return _currentBattleTarget; }
        public long GetCurrentBattleStart()  { lock (_lock) return _currentBattleStart; }
        public long GetCurrentBattleEnd()    { lock (_lock) return _currentBattleEnd; }

        public void SetCurrentTarget(int targetId)
        {
            lock (_lock) { _currentBattleTarget = targetId; }
        }

        public void ToggleBattle(int mobId)
        {
            lock (_lock)
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                if (_currentBattleTarget == mobId)
                {
                    _currentBattleEnd = now;
                    _currentBattleTarget = -1;
                    _recentlyEndedMobs[mobId] = now;
                    return;
                }

                if (_recentlyEndedMobs.TryGetValue(mobId, out long recentEnd))
                    if (now - recentEnd < BattleEndCooldownMs) return;

                _currentBattleStart  = now;
                _currentBattleTarget = mobId;
            }
        }

        // =========================================================================
        // 허수아비 타임아웃
        // =========================================================================
        public bool IsMobDummy(int mobId)
        {
            lock (_lock)
            {
                if (!_mobStorage.TryGetValue(mobId, out int code)) return false;
                return _dummyMobCodes.Contains(code);
            }
        }

        public bool IsCurrentTargetDummy()
        {
            lock (_lock) return IsMobDummy(_currentBattleTarget);
        }

        public void TouchDummyBattle(int mobId, long epoch)
        {
            if (epoch >= 0 && epoch != GetEpoch()) return;
            lock (_lock)
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                _lastDummyHitTime = now;
                if (_currentBattleTarget <= 0)
                {
                    _currentBattleStart  = now;
                    _currentBattleTarget = mobId;
                }
            }
        }

        /// <returns>타임아웃으로 전투가 종료되었으면 true</returns>
        public bool CheckDummyTimeout()
        {
            lock (_lock)
            {
                if (_currentBattleTarget <= 0) return false;
                if (!IsCurrentTargetDummy()) return false;
                long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                if (now - _lastDummyHitTime > DummyTimeoutMs)
                {
                    _currentBattleEnd    = _lastDummyHitTime;
                    _currentBattleTarget = -1;
                    _lastDummyHitTime    = 0;
                    return true;
                }
                return false;
            }
        }

        // =========================================================================
        // 몹 HP
        // =========================================================================
        public void SetMobHp(int mobId, int hp)
        {
            lock (_lock) { _mobHpStorage[mobId] = hp; }
        }

        public int GetMobHp(int mobId)
        {
            lock (_lock)
            {
                _mobHpStorage.TryGetValue(mobId, out int hp);
                return hp;
            }
        }

        // =========================================================================
        // 배틀 로그
        // =========================================================================
        public void SaveBattleLog(BattleLogEntry entry)
        {
            lock (_lock)
            {
                if (_battleLogStorage.Count >= MaxBattleLogSize)
                    _battleLogStorage.RemoveAt(0);
                entry.Index = _battleLogStorage.Count;
                _battleLogStorage.Add(entry);
            }
        }

        public List<BattleLogEntry> GetBattleLog()
        {
            lock (_lock)
            {
                var result = new List<BattleLogEntry>(_battleLogStorage);
                result.Reverse(); // 최신순
                return result;
            }
        }

        public BattleLogEntry GetBattleLogEntry(int index)
        {
            lock (_lock)
            {
                if (index < 0 || index >= _battleLogStorage.Count) return null;
                return _battleLogStorage[index];
            }
        }

        // =========================================================================
        // HardReset (배틀로그 포함 전체 초기화)
        // =========================================================================
        public void HardReset()
        {
            lock (_lock)
            {
                Interlocked.Increment(ref _resetEpoch);
                _battleLogStorage.Clear();
                _byActorStorage.Clear();
                _byTargetStorage.Clear();
                _summonStorage.Clear();
                _mobHpStorage.Clear();
                _mobStorage.Clear();
                _currentBattleTarget = -1;
                _currentBattleStart  = 0;
                _currentBattleEnd    = 0;
                _lastDummyHitTime    = 0;
                _recentlyEndedMobs.Clear();
                _executorId          = 0;
            }
        }
    }
}
