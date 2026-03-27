using Aion2DpsMeter.Utils;

namespace Aion2DpsMeter
{
    public class AppConfig
    {
        public string ServerIp   { get; set; } = "206.127.156.0/24";
        public string ServerPort { get; set; } = "13328";
        public int Timeout       { get; set; } = 10;
        public int SnapshotSize  { get; set; } = 65536;

        public static AppConfig LoadFromProperties(PropertyHandler ph)
        {
            return new AppConfig
            {
                ServerIp    = ph.GetProperty("server.ip",              "206.127.156.0/24"),
                ServerPort  = ph.GetProperty("server.port",            "13328"),
                Timeout     = int.TryParse(ph.GetProperty("server.timeout",         "10"),    out int t)  ? t  : 10,
                SnapshotSize= int.TryParse(ph.GetProperty("server.maxSnapshotSize", "65536"), out int ss) ? ss : 65536
            };
        }
    }
}
