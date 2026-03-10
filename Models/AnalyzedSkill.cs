namespace Aion2DpsMeter.Models
{
    public class AnalyzedSkill
    {
        public int SkillCode       { get; }
        public string SkillName    { get; }
        public long DamageAmount   { get; set; }
        public long DotDamageAmount{ get; set; }
        public int DotTimes        { get; set; }
        public int CritTimes       { get; set; }
        public int Times           { get; set; }
        public int BackTimes       { get; set; }
        public int PerfectTimes    { get; set; }
        public int DoubleTimes     { get; set; }
        public int ParryTimes      { get; set; }

        public AnalyzedSkill(int skillCode, string skillName)
        {
            SkillCode = skillCode;
            SkillName = skillName;
        }
    }
}
