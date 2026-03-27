namespace Aion2DpsMeter.Models
{
    public enum JobClass
    {
        Gladiator,      // 검성
        Templar,        // 수호성
        Assassin,       // 살성
        Ranger,         // 궁성
        Sorcerer,       // 마도성
        Cleric,         // 치유성
        Elementalist,   // 정령성
        Chanter         // 호법성
    }

    public static class JobClassExtensions
    {
        public static string GetKoreanName(this JobClass job)
        {
            switch (job)
            {
                case JobClass.Gladiator:    return "검성";
                case JobClass.Templar:      return "수호성";
                case JobClass.Assassin:     return "살성";
                case JobClass.Ranger:       return "궁성";
                case JobClass.Sorcerer:     return "마도성";
                case JobClass.Cleric:       return "치유성";
                case JobClass.Elementalist: return "정령성";
                case JobClass.Chanter:      return "호법성";
                default:                    return "";
            }
        }

        public static JobClass? FromSkillCode(int code)
        {
            if (code >= 11000000 && code <= 11999999) return JobClass.Gladiator;
            if (code >= 12000000 && code <= 12999999) return JobClass.Templar;
            if (code >= 13000000 && code <= 13999999) return JobClass.Assassin;
            if (code >= 14000000 && code <= 14999999) return JobClass.Ranger;
            if (code >= 15000000 && code <= 15999999) return JobClass.Sorcerer;
            if (code >= 16000000 && code <= 16999999) return JobClass.Elementalist;
            if (code >= 17000000 && code <= 17999999) return JobClass.Cleric;
            if (code >= 18000000 && code <= 18999999) return JobClass.Chanter;
            return null;
        }
    }
}
