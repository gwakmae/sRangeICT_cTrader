using System;
using cAlgo.API;

namespace cAlgo.Indicators;

public static class SriTf
{
    public static string Short(TimeFrame tf)
    {
        var s = tf.ToString();

        if (s == "Minute") return "M1";
        if (s.StartsWith("Minute")) return "M" + s.Replace("Minute", "");
        if (s == "Hour") return "H1";
        if (s.StartsWith("Hour")) return "H" + s.Replace("Hour", "");
        if (s == "Daily") return "D1";
        if (s == "Weekly") return "W1";
        if (s == "Monthly") return "MN";

        return s;
    }

    public static int Seconds(TimeFrame tf)
    {
        string s = Short(tf);

        if (s.StartsWith("M") && int.TryParse(s.Substring(1), out var m))
            return m * 60;

        if (s.StartsWith("H") && int.TryParse(s.Substring(1), out var h))
            return h * 3600;

        if (s == "D1") return 86400;
        if (s == "W1") return 604800;
        if (s == "MN") return 2592000;

        return 300;
    }

    public static string Label(TimeFrame tf)
    {
        string s = Short(tf);

        return s switch
        {
            "M1" => "M1 (1분봉)",
            "M2" => "M2 (2분봉)",
            "M3" => "M3 (3분봉)",
            "M4" => "M4 (4분봉)",
            "M5" => "M5 (5분봉)",
            "M10" => "M10 (10분봉)",
            "M15" => "M15 (15분봉)",
            "M30" => "M30 (30분봉)",
            "H1" => "H1 (1시간봉)",
            "H4" => "H4 (4시간봉)",
            "D1" => "D1 (일봉)",
            "W1" => "W1 (주봉)",
            "MN" => "MN (월봉)",
            _ => s
        };
    }
}
