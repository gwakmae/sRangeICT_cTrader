using System;
using System.Collections.Generic;

namespace cAlgo.Indicators;

public enum SriAnchor
{
    RightUpper,
    RightLower,
    LeftUpper,
    LeftLower,
    LeftCenter
}

public sealed class SriBar
{
    public DateTime Time { get; set; }
    public double Open { get; set; }
    public double High { get; set; }
    public double Low { get; set; }
    public double Close { get; set; }
}

public sealed class FVGItem
{
    public DateTime TStartBar { get; set; }
    public DateTime TBar { get; set; }
    public double Top { get; set; }
    public double Bot { get; set; }
    public bool IsBull { get; set; }
    public bool Mitigated { get; set; }
    public bool Invalidated { get; set; }
}

public sealed class IFVGItem
{
    public DateTime TOriginBar { get; set; }
    public DateTime TMitigatedBar { get; set; }
    public double Top { get; set; }
    public double Bot { get; set; }
    public bool IsBull { get; set; }
    public bool Invalidated { get; set; }
}

public sealed class CISDItem
{
    public DateTime TBar { get; set; }
    public double SwingLevel { get; set; }
    public bool IsBull { get; set; }
    public bool Invalidated { get; set; }
}

public sealed class SriScanResult
{
    public List<FVGItem> Fvgs { get; set; } = new();
    public List<IFVGItem> Ifvgs { get; set; } = new();
    public List<CISDItem> Cisds { get; set; } = new();
}
