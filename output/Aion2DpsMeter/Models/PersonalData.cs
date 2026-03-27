using System.Collections.Generic;

namespace Aion2DpsMeter.Models
{
    public class PersonalData
    {
        public string Nickname           { get; }
        public string Job                { get; set; } = "";
        public double Dps                { get; set; }
        public double Amount             { get; set; }
        public double DamageContribution { get; set; }
        public bool   IsExecutor         { get; set; }
        public int    Server             { get; set; }
        public Dictionary<int, AnalyzedSkill> AnalyzedData { get; } = new Dictionary<int, AnalyzedSkill>();

        public PersonalData(string nickname)
        {
            Nickname = nickname;
        }

        public void ProcessPdp(ParsedDamagePacket pdp)
        {
            Amount += pdp.GetDamage();

            if (!AnalyzedData.ContainsKey(pdp.GetSkillCode()))
                AnalyzedData[pdp.GetSkillCode()] = new AnalyzedSkill(pdp.GetSkillCode(), "");

            var skill = AnalyzedData[pdp.GetSkillCode()];
            if (pdp.IsDoT())
            {
                skill.DotTimes++;
                skill.DotDamageAmount += pdp.GetDamage();
            }
            else
            {
                skill.Times++;
                skill.DamageAmount += pdp.GetDamage();
                if (pdp.IsCrit())                                     skill.CritTimes++;
                if ((pdp.GetSpecials() & SpecialDamage.Back)    != 0) skill.BackTimes++;
                if ((pdp.GetSpecials() & SpecialDamage.Parry)   != 0) skill.ParryTimes++;
                if ((pdp.GetSpecials() & SpecialDamage.Double)  != 0) skill.DoubleTimes++;
                if ((pdp.GetSpecials() & SpecialDamage.Perfect) != 0) skill.PerfectTimes++;
            }
        }
    }
}
