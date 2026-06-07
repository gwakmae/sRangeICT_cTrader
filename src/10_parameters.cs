using cAlgo.API;

namespace cAlgo.Indicators;

public partial class SRangeICT
{
    [Parameter("Start Bars Ago", DefaultValue = 10, MinValue = 0, Group = "Set Range")]
    public int InpStartBarsAgo { get; set; }

    [Parameter("End Bars Ago", DefaultValue = 0, MinValue = 0, Group = "Set Range")]
    public int InpEndBarsAgo { get; set; }

    [Parameter("Auto Extend End", DefaultValue = false, Group = "Set Range")]
    public bool InpAutoExtendEnd { get; set; }

    [Parameter("Start Color", DefaultValue = "DodgerBlue", Group = "Set Range")]
    public Color InpStartColor { get; set; }

    [Parameter("End Color", DefaultValue = "Magenta", Group = "Set Range")]
    public Color InpEndColor { get; set; }

    [Parameter("Range Style", DefaultValue = LineStyle.Lines, Group = "Set Range")]
    public LineStyle InpRangeStyle { get; set; }

    [Parameter("Range Line Width", DefaultValue = 3, MinValue = 1, MaxValue = 5, Group = "Set Range")]
    public int InpRangeLineWidth { get; set; }

    [Parameter("Range Show Label", DefaultValue = true, Group = "Set Range")]
    public bool InpRangeShowLabel { get; set; }

    [Parameter("Range Label Size", DefaultValue = 9, MinValue = 6, MaxValue = 24, Group = "Set Range")]
    public int InpRangeLabelSize { get; set; }

    [Parameter("Fixed Extend Bars", DefaultValue = 3, MinValue = 1, MaxValue = 50, Group = "Range Mode")]
    public int InpFixedExtendBars { get; set; }

    [Parameter("Box Right Bars Auto", DefaultValue = 5, MinValue = 1, MaxValue = 100, Group = "Range Mode")]
    public int InpBoxRightBarsAuto { get; set; }

    [Parameter("Show Box EQ Labels", DefaultValue = true, Group = "Box Labels")]
    public bool InpShowBoxLabels { get; set; }

    [Parameter("Box Label Offset", DefaultValue = 2, MinValue = 0, MaxValue = 50, Group = "Box Labels")]
    public int InpBoxLabelOffset { get; set; }

    [Parameter("Show 50% Mid Line", DefaultValue = true, Group = "Mid Line")]
    public bool InpShowMidLine { get; set; }

    [Parameter("Mid Line Width", DefaultValue = 1, MinValue = 1, MaxValue = 5, Group = "Mid Line")]
    public int InpMidLineWidth { get; set; }

    [Parameter("Scan TimeFrame", DefaultValue = "Minute5", Group = "Scan")]
    public TimeFrame InpScanTF { get; set; }

    [Parameter("Lookback Bars", DefaultValue = 200, MinValue = 20, MaxValue = 5000, Group = "Scan")]
    public int InpLookback { get; set; }

    [Parameter("Label Offset", DefaultValue = 6, MinValue = 1, MaxValue = 100, Group = "Scan")]
    public int InpLabelOffset { get; set; }

    [Parameter("Box Right Bars", DefaultValue = 10, MinValue = 1, MaxValue = 200, Group = "Display")]
    public int InpBoxRightBars { get; set; }

    [Parameter("Max FVG", DefaultValue = 5, MinValue = 0, MaxValue = 100, Group = "Display")]
    public int InpMaxFVG { get; set; }

    [Parameter("Max IFVG", DefaultValue = 5, MinValue = 0, MaxValue = 100, Group = "Display")]
    public int InpMaxIFVG { get; set; }

    [Parameter("Max CISD", DefaultValue = 3, MinValue = 0, MaxValue = 100, Group = "Display")]
    public int InpMaxCISD { get; set; }

    [Parameter("Tag Latest Only", DefaultValue = true, Group = "Display")]
    public bool InpTagLatestOnly { get; set; }

    [Parameter("FVG ON", DefaultValue = true, Group = "FVG")]
    public bool InpFVGOn { get; set; }

    [Parameter("FVG Min Points", DefaultValue = 0, MinValue = 0, Group = "FVG")]
    public int InpFVGMinPts { get; set; }

    [Parameter("FVG Bull Color", DefaultValue = "4162FF", Group = "FVG")]
    public Color InpFVGBullClr { get; set; }

    [Parameter("FVG Bear Color", DefaultValue = "FF5252", Group = "FVG")]
    public Color InpFVGBearClr { get; set; }

    [Parameter("FVG Style", DefaultValue = LineStyle.Solid, Group = "FVG")]
    public LineStyle InpFVGStyle { get; set; }

    [Parameter("FVG Width", DefaultValue = 2, MinValue = 1, MaxValue = 5, Group = "FVG")]
    public int InpFVGWidth { get; set; }

    [Parameter("IFVG ON", DefaultValue = true, Group = "IFVG")]
    public bool InpIFVGOn { get; set; }

    [Parameter("IFVG Bull Color", DefaultValue = "00BCD4", Group = "IFVG")]
    public Color InpIFVGBullClr { get; set; }

    [Parameter("IFVG Bear Color", DefaultValue = "FF9800", Group = "IFVG")]
    public Color InpIFVGBearClr { get; set; }

    [Parameter("IFVG Style", DefaultValue = LineStyle.Solid, Group = "IFVG")]
    public LineStyle InpIFVGStyle { get; set; }

    [Parameter("IFVG Width", DefaultValue = 2, MinValue = 1, MaxValue = 5, Group = "IFVG")]
    public int InpIFVGWidth { get; set; }

    [Parameter("IFVG Min Bars", DefaultValue = 3, MinValue = 1, MaxValue = 50, Group = "IFVG")]
    public int InpIFVGMinBars { get; set; }

    [Parameter("CISD ON", DefaultValue = true, Group = "CISD")]
    public bool InpCISDOn { get; set; }

    [Parameter("CISD Left", DefaultValue = 5, MinValue = 1, MaxValue = 50, Group = "CISD")]
    public int InpCISDLeft { get; set; }

    [Parameter("CISD Right", DefaultValue = 2, MinValue = 1, MaxValue = 50, Group = "CISD")]
    public int InpCISDRight { get; set; }

    [Parameter("CISD Bull Color", DefaultValue = "LimeGreen", Group = "CISD")]
    public Color InpCISDBullClr { get; set; }

    [Parameter("CISD Bear Color", DefaultValue = "OrangeRed", Group = "CISD")]
    public Color InpCISDBearClr { get; set; }

    [Parameter("Invalid Count", DefaultValue = 2, MinValue = 1, MaxValue = 10, Group = "Invalidation")]
    public int InpInvalidCount { get; set; }

    [Parameter("Show Right Labels", DefaultValue = true, Group = "Labels")]
    public bool InpShowLblR { get; set; }

    [Parameter("Label Font Size", DefaultValue = 10, MinValue = 6, MaxValue = 30, Group = "Labels")]
    public int InpLblFontSize { get; set; }

    [Parameter("Expired End Color", DefaultValue = "Red", Group = "Expired")]
    public Color InpExpEndClr { get; set; }

    [Parameter("Expired End Width", DefaultValue = 1, MinValue = 1, MaxValue = 5, Group = "Expired")]
    public int InpExpEndWidth { get; set; }

    [Parameter("Expired End Style", DefaultValue = LineStyle.Dots, Group = "Expired")]
    public LineStyle InpExpEndStyle { get; set; }

    [Parameter("Expired Show Label", DefaultValue = true, Group = "Expired")]
    public bool InpExpShowLabel { get; set; }

    [Parameter("Alert FVG", DefaultValue = true, Group = "Alerts")]
    public bool InpAltFVG { get; set; }

    [Parameter("Alert IFVG", DefaultValue = true, Group = "Alerts")]
    public bool InpAltIFVG { get; set; }

    [Parameter("Alert CISD", DefaultValue = true, Group = "Alerts")]
    public bool InpAltCISD { get; set; }

    [Parameter("Alert Print", DefaultValue = true, Group = "Alerts")]
    public bool InpAltPopup { get; set; }

    [Parameter("Alert Range Only", DefaultValue = true, Group = "Alerts")]
    public bool InpAltRangeOnly { get; set; }

    [Parameter("Alert Range Expired", DefaultValue = false, Group = "Alerts")]
    public bool InpAltRangeExpired { get; set; }

    [Parameter("Legend ON", DefaultValue = true, Group = "Legend")]
    public bool InpLegendOn { get; set; }

    [Parameter("Legend Font Size", DefaultValue = 8, MinValue = 6, MaxValue = 20, Group = "Legend")]
    public int InpLegendFS { get; set; }

    [Parameter("Debug", DefaultValue = false, Group = "Debug")]
    public bool InpDebug { get; set; }
}
