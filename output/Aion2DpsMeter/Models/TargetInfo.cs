using System;
using System.Collections.Generic;

namespace Aion2DpsMeter.Models
{
    public class TargetInfo
    {
        private readonly int _targetId;
        private long _damagedAmount;
        private long _targetDamageStarted;
        private long _targetDamageEnded;
        private readonly HashSet<Guid> _processedUuid = new HashSet<Guid>();

        public TargetInfo(int targetId, long damagedAmount, long started, long ended)
        {
            _targetId = targetId;
            _damagedAmount = damagedAmount;
            _targetDamageStarted = started;
            _targetDamageEnded = ended;
        }

        public int TargetId => _targetId;
        public long DamagedAmount => _damagedAmount;

        public void ProcessPdp(ParsedDamagePacket pdp)
        {
            if (_processedUuid.Contains(pdp.GetUuid())) return;
            _damagedAmount += pdp.GetDamage();
            long ts = pdp.GetTimestamp();
            if (ts < _targetDamageStarted)
                _targetDamageStarted = ts;
            else if (ts > _targetDamageEnded)
                _targetDamageEnded = ts;
            _processedUuid.Add(pdp.GetUuid());
        }

        public long ParseBattleTime() => _targetDamageEnded - _targetDamageStarted;
    }
}
