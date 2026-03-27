using System.Collections.Generic;

namespace Aion2DpsMeter.Models
{
    public class DpsData
    {
        public Dictionary<int, PersonalData> Map { get; } = new Dictionary<int, PersonalData>();
        public string TargetName  { get; set; } = "";
        public long   BattleTime  { get; set; }
        public long   BattleStart { get; set; }
        public long   BattleEnd   { get; set; }
        public string MobName     { get; set; } = "";
        public bool   IsBoss      { get; set; }
        public int    RemainHp    { get; set; }
    }
}
