using System;
using cAlgo.API;

namespace cAlgo.Indicators;

public partial class SRangeICT
{
    private void DrawRect(string name, DateTime t1, double p1, DateTime t2, double p2, Color color, int width, LineStyle style)
    {
        var r = Chart.DrawRectangle(name, t1, p1, t2, p2, color);
        r.Thickness = width;
        r.LineStyle = style;
        r.IsFilled = false;
        r.IsInteractive = false;
    }

    private void DrawHLine(string name, DateTime t1, DateTime t2, double price, Color color, LineStyle style, int width)
    {
        var l = Chart.DrawTrendLine(name, t1, price, t2, price, color, width, style);
        l.IsInteractive = false;
    }

    private void DrawTextAt(string name, DateTime t, double price, string text, Color color, SriAnchor anchor, int fontSize = 0)
    {
        var txt = Chart.DrawText(name, text, t, price, color);
        txt.FontSize = fontSize > 0 ? fontSize : InpLblFontSize;
        txt.IsInteractive = false;

        switch (anchor)
        {
            case SriAnchor.RightUpper:
                txt.HorizontalAlignment = HorizontalAlignment.Right;
                txt.VerticalAlignment = VerticalAlignment.Top;
                break;

            case SriAnchor.RightLower:
                txt.HorizontalAlignment = HorizontalAlignment.Right;
                txt.VerticalAlignment = VerticalAlignment.Bottom;
                break;

            case SriAnchor.LeftLower:
                txt.HorizontalAlignment = HorizontalAlignment.Left;
                txt.VerticalAlignment = VerticalAlignment.Bottom;
                break;

            default:
                txt.HorizontalAlignment = HorizontalAlignment.Left;
                txt.VerticalAlignment = VerticalAlignment.Top;
                break;
        }
    }

    private void DrawMarker(string name, DateTime t, double price, string text, Color color)
    {
        var m = Chart.DrawText(name, text, t, price, color);
        m.FontSize = Math.Max(8, InpLblFontSize);
        m.IsInteractive = false;
        m.HorizontalAlignment = HorizontalAlignment.Center;
        m.VerticalAlignment = VerticalAlignment.Center;
    }

    private void DrawVLine(string name, DateTime t, Color color, int width, LineStyle style)
    {
        var v = Chart.DrawVerticalLine(name, t, color, width, style);
        v.IsInteractive = false;
    }

    private void DrawStatic(string name, string text, Color color, VerticalAlignment v, HorizontalAlignment h, int fontSize)
    {
        var st = Chart.DrawStaticText(name, text, v, h, color);
        st.FontSize = fontSize;
    }

    private string PriceFmt(double p)
    {
        return p.ToString("F" + Symbol.Digits);
    }

    private string TimeFmt(DateTime t)
    {
        return t.ToString("yyyy-MM-dd HH:mm");
    }

    private string TimeShort(DateTime t)
    {
        return t.ToString("HH:mm");
    }

    private int StartIdx(int total, int maxShow)
    {
        if (maxShow <= 0 || total <= maxShow) return 0;
        return total - maxShow;
    }
}
