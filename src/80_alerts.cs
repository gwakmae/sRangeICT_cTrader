using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;

namespace cAlgo.Indicators;

public partial class SRangeICT
{
    private readonly DateTime[] _lastAlertBar = new DateTime[3];
    private DateTime _expiredAlertedRange = DateTime.MinValue;

    private DateTime ToKst(DateTime serverTime)
    {
        return serverTime.ToUniversalTime().AddHours(9);
    }

    private string TimeKst(DateTime t)
    {
        return ToKst(t).ToString("yyyy-MM-dd HH:mm") + " KST";
    }

    private void CheckAlerts(List<FVGItem> fvgs, List<IFVGItem> ifvgs, List<CISDItem> cisds, bool isRange, DateTime rStart, DateTime rEnd)
    {
        if (!_allOn) return;
        if (!InpAltPopup) return;
        if (InpAltRangeOnly && !isRange) return;

        if (InpAltFVG) CheckFVGAlert(fvgs);
        if (InpAltIFVG) CheckIFVGAlert(ifvgs);
        if (InpAltCISD) CheckCISDAlert(cisds);
    }

    private DateTime RefBar2()
    {
        var bars = MarketData.GetBars(InpScanTF);
        if (bars == null || bars.Count < 3)
            return DateTime.MinValue;

        return bars.OpenTimes[bars.Count - 3];
    }

    private void CheckFVGAlert(List<FVGItem> items)
    {
        if (items == null || items.Count == 0) return;

        DateTime refBar = RefBar2();
        if (refBar <= DateTime.MinValue) return;
        if (_lastAlertBar[0] == refBar) return;

        var item = items[items.Count - 1];
        if (item.TBar != refBar) return;

        _lastAlertBar[0] = refBar;
        SendFVGAlert(item);
    }

    private void CheckIFVGAlert(List<IFVGItem> items)
    {
        if (items == null || items.Count == 0) return;

        DateTime refBar = RefBar2();
        if (refBar <= DateTime.MinValue) return;
        if (_lastAlertBar[1] == refBar) return;

        var item = items[items.Count - 1];
        if (item.TMitigatedBar != refBar) return;

        _lastAlertBar[1] = refBar;
        SendIFVGAlert(item);
    }

    private void CheckCISDAlert(List<CISDItem> items)
    {
        if (items == null || items.Count == 0) return;

        DateTime refBar = RefBar2();
        if (refBar <= DateTime.MinValue) return;
        if (_lastAlertBar[2] == refBar) return;

        var item = items[items.Count - 1];
        if (item.TBar != refBar) return;

        _lastAlertBar[2] = refBar;
        SendCISDAlert(item);
    }

    private void SendFVGAlert(FVGItem item)
    {
        string dir = item.IsBull ? "🔵 상승" : "🔴 하락";

        string msg =
            $"[{SymbolName} {SriTf.Short(InpScanTF)}] ✅ FVG 확정 {dir}\n" +
            $"KST    : {TimeKst(item.TBar)}\n" +
            $"TF     : {SriTf.Label(InpScanTF)}\n" +
            $"구간   : {PriceFmt(item.Bot)} ~ {PriceFmt(item.Top)}\n" +
            $"패턴   : Fair Value Gap";

        Print(msg);
        DrawStatic(SRI_PREFIX + "last_alert", msg, Color.Yellow, VerticalAlignment.Top, HorizontalAlignment.Right, 11);
    }

    private void SendIFVGAlert(IFVGItem item)
    {
        string dir = item.IsBull ? "🔵 상승" : "🔴 하락";

        string msg =
            $"[{SymbolName} {SriTf.Short(InpScanTF)}] ✅ iFVG 확정 {dir}\n" +
            $"KST    : {TimeKst(item.TMitigatedBar)}\n" +
            $"TF     : {SriTf.Label(InpScanTF)}\n" +
            $"구간   : {PriceFmt(item.Bot)} ~ {PriceFmt(item.Top)}\n" +
            $"원본   : {TimeKst(item.TOriginBar)}\n" +
            $"무력화 : {TimeKst(item.TMitigatedBar)}";

        Print(msg);
        DrawStatic(SRI_PREFIX + "last_alert", msg, Color.Yellow, VerticalAlignment.Top, HorizontalAlignment.Right, 11);
    }

    private void SendCISDAlert(CISDItem item)
    {
        string dir = item.IsBull ? "🔵 상승" : "🔴 하락";

        string msg =
            $"[{SymbolName} {SriTf.Short(InpScanTF)}] ✅ CISD 확정 {dir}\n" +
            $"KST    : {TimeKst(item.TBar)}\n" +
            $"TF     : {SriTf.Label(InpScanTF)}\n" +
            $"레벨   : {PriceFmt(item.SwingLevel)}\n" +
            $"기준   : {(item.IsBull ? "스윙 고점 상향 돌파" : "스윙 저점 하향 돌파")}\n" +
            $"CISD — 트렌드라인/유동성 체크 후 진입 고려";

        Print(msg);
        DrawStatic(SRI_PREFIX + "last_alert", msg, Color.Yellow, VerticalAlignment.Top, HorizontalAlignment.Right, 11);
    }

    private void CheckExpiredAlert(bool expired, DateTime rEnd, DateTime curBar)
    {
        if (!expired) return;
        if (!InpAltRangeExpired) return;
        if (_expiredAlertedRange == rEnd) return;

        _expiredAlertedRange = rEnd;

        string msg =
            $"[{SymbolName} {SriTf.Short(InpScanTF)}] ⚠ Range 만료\n" +
            $"종료선: {TimeFmt(rEnd)}\n" +
            $"현재봉: {TimeFmt(curBar)}";

        Print(msg);
        DrawStatic(SRI_PREFIX + "expired_banner", "⚠ RANGE EXPIRED — SetRange 버튼 클릭", Color.Red, VerticalAlignment.Top, HorizontalAlignment.Center, InpLegendFS + 3);
    }
}
