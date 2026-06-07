using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo.Indicators;

public partial class SRangeICT
{
    private const string SRI_VLINE_START = "H4PD_RangeStart";
    private const string SRI_VLINE_END = "H4PD_RangeEnd";
    private const string SRI_VLINE_START_LABEL = "H4PD_RangeStart_Lbl";
    private const string SRI_VLINE_END_LABEL = "H4PD_RangeEnd_Lbl";
    private const string SRI_PREFIX = "SRI_";

    private bool ReadRange(out DateTime start, out DateTime end)
    {
        start = DateTime.MinValue;
        end = DateTime.MinValue;

        var s = Chart.FindObject(SRI_VLINE_START) as ChartVerticalLine;
        var e = Chart.FindObject(SRI_VLINE_END) as ChartVerticalLine;

        if (s == null || e == null)
            return false;

        DateTime t1 = s.Time;
        DateTime t2 = e.Time;

        if (t1 <= DateTime.MinValue || t2 <= DateTime.MinValue)
            return false;

        start = t1 < t2 ? t1 : t2;
        end = t1 < t2 ? t2 : t1;

        return true;
    }

    private bool HasRangeVLines()
    {
        return Chart.FindObject(SRI_VLINE_START) != null &&
               Chart.FindObject(SRI_VLINE_END) != null;
    }

    private bool IsRangeExpired(DateTime rEnd)
    {
        if (rEnd <= DateTime.MinValue) return false;

        var scanBars = MarketData.GetBars(InpScanTF);
        if (scanBars == null || scanBars.Count == 0)
            return false;

        DateTime curBar = scanBars.OpenTimes[scanBars.Count - 1];
        return curBar > rEnd;
    }

    private DateTime BoxRightTime(DateTime rStart, DateTime rEnd)
    {
        int sec = SriTf.Seconds(InpScanTF);

        var scanBars = MarketData.GetBars(InpScanTF);
        DateTime curBar = scanBars != null && scanBars.Count > 0
            ? scanBars.OpenTimes[scanBars.Count - 1]
            : Server.Time;

        if (rStart > DateTime.MinValue && rEnd > DateTime.MinValue)
        {
            if (_autoExtend)
                return curBar.AddSeconds(sec * Math.Max(InpBoxRightBarsAuto, 5));

            if (_fixedMode)
                return rEnd.AddSeconds(sec * Math.Max(InpFixedExtendBars, 3));

            return rEnd.AddSeconds(sec * 2);
        }

        return curBar.AddSeconds(sec * Math.Max(InpBoxRightBars, 10));
    }

    private DateTime BoxRightTime()
    {
        if (ReadRange(out var s, out var e))
            return BoxRightTime(s, e);

        return BoxRightTime(DateTime.MinValue, DateTime.MinValue);
    }

    private double LabelY()
    {
        int count = Math.Min(Bars.Count, 300);
        if (count <= 5)
            return Symbol.Bid;

        double hi = double.MinValue;
        double lo = double.MaxValue;

        for (int i = Bars.Count - count; i < Bars.Count; i++)
        {
            hi = Math.Max(hi, Bars.HighPrices[i]);
            lo = Math.Min(lo, Bars.LowPrices[i]);
        }

        return hi > lo ? hi - (hi - lo) * 0.03 : Symbol.Bid;
    }

    private void CreateRangeVLines(DateTime tStart, DateTime tEnd)
    {
        DeleteRangeVLines();

        var s = Chart.DrawVerticalLine(SRI_VLINE_START, tStart, InpStartColor, InpRangeLineWidth, InpRangeStyle);
        s.IsInteractive = true;

        var e = Chart.DrawVerticalLine(SRI_VLINE_END, tEnd, InpEndColor, InpRangeLineWidth, InpRangeStyle);
        e.IsInteractive = true;

        if (InpRangeShowLabel)
        {
            double y = LabelY();

            var t1 = Chart.DrawText(SRI_VLINE_START_LABEL, "◀ START", tStart, y, InpStartColor);
            t1.FontSize = InpRangeLabelSize;
            t1.IsInteractive = true;

            var t2 = Chart.DrawText(SRI_VLINE_END_LABEL, "END ▶", tEnd, y, InpEndColor);
            t2.FontSize = InpRangeLabelSize;
            t2.IsInteractive = true;
        }
    }

    private void DeleteRangeVLines()
    {
        Chart.RemoveObject(SRI_VLINE_START);
        Chart.RemoveObject(SRI_VLINE_END);
        Chart.RemoveObject(SRI_VLINE_START_LABEL);
        Chart.RemoveObject(SRI_VLINE_END_LABEL);
    }

    private void UpdateRangeEnd(DateTime tNew)
    {
        var e = Chart.FindObject(SRI_VLINE_END) as ChartVerticalLine;
        if (e != null)
            e.Time = tNew;

        var lbl = Chart.FindObject(SRI_VLINE_END_LABEL) as ChartText;
        if (lbl != null)
        {
            lbl.Time = tNew;
            lbl.Y = LabelY();
        }
    }

    private void CleanupSriObjects(bool keepButtons = true)
    {
        var objects = Chart.FindAllObjects<ChartObject>();

        foreach (var obj in objects)
        {
            if (obj == null || string.IsNullOrEmpty(obj.Name))
                continue;

            if (obj.Name == SRI_VLINE_START || obj.Name == SRI_VLINE_END)
                continue;

            if (obj.Name == SRI_VLINE_START_LABEL || obj.Name == SRI_VLINE_END_LABEL)
                continue;

            if (keepButtons && obj.Name.StartsWith(SRI_PREFIX + "btn_", StringComparison.Ordinal))
                continue;

            if (obj.Name.StartsWith(SRI_PREFIX, StringComparison.Ordinal))
                Chart.RemoveObject(obj.Name);
        }
    }


    private List<SriBar> LoadScanBars(bool isRange, DateTime rStart, DateTime rEnd)
    {
        var src = MarketData.GetBars(InpScanTF);
        var list = new List<SriBar>();

        if (src == null || src.Count < 3)
            return list;

        int lastClosed = Math.Max(0, src.Count - 2);

        if (isRange)
        {
            for (int i = 0; i <= lastClosed; i++)
            {
                DateTime t = src.OpenTimes[i];

                if (t < rStart || t > rEnd)
                    continue;

                list.Add(ToSriBar(src, i));
            }
        }
        else
        {
            int start = Math.Max(0, lastClosed - InpLookback + 1);

            for (int i = start; i <= lastClosed; i++)
                list.Add(ToSriBar(src, i));
        }

        return list;
    }

    private SriBar ToSriBar(Bars bars, int i)
    {
        return new SriBar
        {
            Time = bars.OpenTimes[i],
            Open = bars.OpenPrices[i],
            High = bars.HighPrices[i],
            Low = bars.LowPrices[i],
            Close = bars.ClosePrices[i]
        };
    }
}
