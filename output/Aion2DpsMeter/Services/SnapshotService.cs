using System;
using System.IO;
using System.Text;
using Aion2DpsMeter.Models;

namespace Aion2DpsMeter.Services
{
    public static class SnapshotService
    {
        public static void SaveSnapshot(DpsData data, string folderPath)
        {
            Directory.CreateDirectory(folderPath);
            string fileName = $"snapshot_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string fullPath = Path.Combine(folderPath, fileName);

            var sb = new StringBuilder();
            sb.AppendLine($"=== Aion2DpsMeter 스냅샷 ===");
            sb.AppendLine($"시각: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"보스: {(string.IsNullOrEmpty(data.TargetName) ? "(알 수 없음)" : data.TargetName)}");
            sb.AppendLine($"전투시간: {FormatTime(data.BattleTime)}");
            sb.AppendLine();

            int rank = 1;
            foreach (var kv in data.Map)
            {
                var p = kv.Value;
                sb.AppendLine($"[{rank++}] {p.Nickname} ({p.Job})");
                sb.AppendLine($"  DPS: {p.Dps:F0}/초  기여도: {p.DamageContribution:F1}%  총 딜량: {p.Amount:F0}");

                foreach (var sk in p.AnalyzedData.Values)
                {
                    string name = string.IsNullOrEmpty(sk.SkillName) ? $"[{sk.SkillCode}]" : sk.SkillName;
                    sb.AppendLine($"  - {name}: {sk.DamageAmount:N0} ({sk.Times}회)");
                }
                sb.AppendLine();
            }

            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }

        private static string FormatTime(long ms)
        {
            int sec = (int)(ms / 1000);
            return $"{sec / 60:D2}:{sec % 60:D2}";
        }
    }
}
