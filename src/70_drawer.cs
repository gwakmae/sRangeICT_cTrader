using System;
using System.Collections.Generic;
using cAlgo.API;

namespace cAlgo.Indicators;

public partial class SRangeICT
{
    private void DrawFVG(List<FVGItem> items, DateTime tRight)
    {
        if (!_allOn || items == null || items.Count == 0) return;

        int s = StartIdx(items.Count, InpMaxFVG);
        int last = items.Count - 1;
        string tf = SriTf.Short(InpScanTF);

        for (int i = s; i < items.Count; i++)
        {
            var it = items[i];

            Color clr = it.IsBull ? InpFVGBullClr : InpFVGBearClr;
            string sym = it.IsBull ? "▲" : "▼";
            string baseName = $"{SRI_PREFIX}FVG_{i}_{(it.IsBull ? "B" : "S")}";
            double mid = (it.Top + it.Bot) / 2.0;

            DrawRect(baseName + "_box", it.TStartBar, it.Top, tRight, it.Bot, clr, InpFVGWidth, InpFVGStyle);

            if (InpShowMidLine)
                DrawHLine(baseName + "_mid", it.TStartBar, tRight, mid, clr, LineStyle.Dots, InpMidLineWidth);

            if (InpShowBoxLabels)
            {
                DateTime tLbl = it.TStartBar.AddSeconds(SriTf.Seconds(InpScanTF) * InpBoxLabelOffset);
                DrawTextAt(baseName + "_eqLbl", tLbl, mid, $"F{i + 1}{sym} {PriceFmt(mid)}", clr, SriAnchor.LeftCenter, InpLblFontSize + 2);
            }

            bool drawTag = InpShowLblR && (!InpTagLatestOnly || i == last);
            if (drawTag)
                DrawTextAt(baseName + "_tag", tRight, it.IsBull ? it.Top : it.Bot, $"F{i + 1}{sym}", clr,
                    it.IsBull ? SriAnchor.RightLower : SriAnchor.RightUpper);
        }
    }

    private void DrawIFVG(List<IFVGItem> items, DateTime tRight)
    {
        if (!_allOn || items == null || items.Count == 0) return;

        int s = StartIdx(items.Count, InpMaxIFVG);
        int last = items.Count - 1;

        for (int i = s; i < items.Count; i++)
        {
            var it = items[i];

            Color clr = it.IsBull ? InpIFVGBullClr : InpIFVGBearClr;
            string sym = it.IsBull ? "▲" : "▼";
            string baseName = $"{SRI_PREFIX}IFVG_{i}_{(it.IsBull ? "B" : "S")}";
            double mid = (it.Top + it.Bot) / 2.0;

            DrawRect(baseName + "_box", it.TMitigatedBar, it.Top, tRight, it.Bot, clr, InpIFVGWidth + 1, InpIFVGStyle);

            if (InpShowMidLine)
                DrawHLine(baseName + "_mid", it.TMitigatedBar, tRight, mid, clr, LineStyle.Dots, InpMidLineWidth);

            if (InpShowBoxLabels)
            {
                DateTime tLbl = it.TMitigatedBar.AddSeconds(SriTf.Seconds(InpScanTF) * InpBoxLabelOffset);
                DrawTextAt(baseName + "_eqLbl", tLbl, mid, $"IF{i + 1}{sym} {PriceFmt(mid)}", clr, SriAnchor.LeftCenter, InpLblFontSize + 2);
            }

            DrawMarker(baseName + "_mit", it.TMitigatedBar, mid, "⚡", clr);

            bool drawTag = InpShowLblR && (!InpTagLatestOnly || i == last);
            if (drawTag)
                DrawTextAt(baseName + "_tag", tRight, it.IsBull ? it.Top : it.Bot, $"IF{i + 1}{sym}", clr,
                    it.IsBull ? SriAnchor.RightLower : SriAnchor.RightUpper);
        }
    }

    private void DrawCISD(List<CISDItem> items, DateTime tRight)
    {
        if (!_allOn || items == null || items.Count == 0) return;

        int s = StartIdx(items.Count, InpMaxCISD);
        int last = items.Count - 1;

        for (int i = s; i < items.Count; i++)
        {
            var it = items[i];

            Color clr = it.IsBull ? InpCISDBullClr : InpCISDBearClr;
            string sym = it.IsBull ? "▲" : "▼";
            string baseName = $"{SRI_PREFIX}CISD_{i}_{(it.IsBull ? "B" : "S")}";

            DrawHLine(baseName + "_level", it.TBar, tRight, it.SwingLevel, clr, LineStyle.Dots, 1);

            if (InpShowBoxLabels)
            {
                DateTime tLbl = it.TBar.AddSeconds(SriTf.Seconds(InpScanTF) * InpBoxLabelOffset);
                DrawTextAt(baseName + "_lvlLbl", tLbl, it.SwingLevel, $"C{i + 1}{sym} {PriceFmt(it.SwingLevel)}", clr, SriAnchor.LeftCenter, InpLblFontSize + 2);
            }

            bool drawTag = InpShowLblR && (!InpTagLatestOnly || i == last);
            if (drawTag)
                DrawTextAt(baseName + "_tag", tRight, it.SwingLevel, $"C{i + 1}{sym}", clr,
                    it.IsBull ? SriAnchor.RightLower : SriAnchor.RightUpper);
        }
    }

    private void DrawLegend(int fvgCnt, int ifvgCnt, int cisdCnt, bool isRange, DateTime rStart, DateTime rEnd)
    {
        if (!InpLegendOn) return;

        string mode = _autoExtend ? "AUTO ∞" : _fixedMode ? $"FIX +{InpFixedExtendBars}" : "수동";
        string range = isRange ? $"{TimeShort(rStart)}~{TimeShort(rEnd)}" : $"{InpLookback} bars";
        string onoff = _allOn ? "ON" : "OFF";

        string text =
            $"SRangeICT [{SriTf.Short(InpScanTF)}]\n" +
            $"▷ {mode} | {range}\n" +
            $"▷ Pattern: {onoff}\n" +
            $"□ FVG: {fvgCnt}\n" +
            $"▣ IFVG: {ifvgCnt}\n" +
            $"▲▼ CISD: {cisdCnt}\n" +
            $"Hover/labels for details";

        DrawStatic(SRI_PREFIX + "legend", text, Color.White, VerticalAlignment.Top, HorizontalAlignment.Left, InpLegendFS);
    }

    private void DrawExpiredMarker(DateTime rEnd)
    {
        DrawVLine(SRI_PREFIX + "expired_vline", rEnd, InpExpEndClr, InpExpEndWidth, InpExpEndStyle);

        if (InpExpShowLabel)
            DrawTextAt(SRI_PREFIX + "expired_label", rEnd, LabelY(), "RANGE END ▶", InpExpEndClr, SriAnchor.LeftUpper, InpLblFontSize);
    }
}
