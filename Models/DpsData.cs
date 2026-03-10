using System.Collections.Generic;

namespace Aion2DpsMeter.Models
{
    public class DpsData
    {
        public Dictionary<int, PersonalData> Map { get; } = new Dictionary<int, PersonalData>();
        public string TargetName { get; set; } = "";
        public long BattleTime  { get; set; }
    }
}
