using System.Collections.Generic;

namespace Aion2DpsMeter.Models
{
    /// <summary>
    /// 전투 기록 단일 항목. BattleLogRepository 역할.
    /// </summary>
    public class BattleLogEntry
    {
        public int    Index       { get; set; }
        public string MobName     { get; set; } = "알 수 없음";
        public bool   IsBoss      { get; set; }
        public long   BattleStart { get; set; }
        public long   BattleEnd   { get; set; }

        public long BattleTime => BattleEnd > BattleStart ? BattleEnd - BattleStart : 0;

        public double TotalDamage { get; set; }

        public List<string> Contributors { get; set; } = new List<string>();

        /// <summary>uid → PersonalData 스냅샷</summary>
        public Dictionary<int, PersonalData> PlayerData { get; set; }
            = new Dictionary<int, PersonalData>();
    }
}
