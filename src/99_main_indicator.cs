using System;

using cAlgo.API;

using cAlgo.API.Internals;



namespace cAlgo.Indicators;



[Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]

public partial class SRangeICT : Indicator

{

    private DateTime _lastProcessedBar = DateTime.MinValue;



    protected override void Initialize()

    {

        CreateButtons();



        DateTime tStart = BarTimeAgo(Bars, InpStartBarsAgo);

        DateTime tEnd;



        if (InpAutoExtendEnd)

        {

            DateTime curBar = Bars.OpenTimes[Bars.Count - 1];

            tEnd = curBar.AddSeconds(SriTf.Seconds(TimeFrame) * 2);

        }

        else

        {

            tEnd = BarTimeAgo(Bars, InpEndBarsAgo);

        }



        if (tStart > tEnd)

        {

            var tmp = tStart;

            tStart = tEnd;

            tEnd = tmp;

        }



        CreateRangeVLines(tStart, tEnd);



        _lastProcessedBar = Bars.Count > 0

            ? Bars.OpenTimes[Bars.Count - 1]

            : DateTime.MinValue;



        Print($"[SRI] SetRange 생성: start={TimeFmt(tStart)}, end={TimeFmt(tEnd)}");



        // 초기 1회 즉시 스캔

        RunSriScan(true);

    }



    public override void Calculate(int index)

    {

        if (index != Bars.Count - 1)

            return;



        if (_buttonPanel == null)

            CreateButtons();



        DateTime curBar = Bars.OpenTimes[Bars.Count - 1];



        bool isNewBar = _lastProcessedBar != DateTime.MinValue &&

                        curBar != _lastProcessedBar;



        if (isNewBar)

        {

            _lastProcessedBar = curBar;



            HandleAutoExtendOnNewBar(curBar);

        }

        else if (_lastProcessedBar == DateTime.MinValue)

        {

            _lastProcessedBar = curBar;

        }



        // 새 봉도 아니고 강제 재스캔도 아니면 아무것도 안 함

        if (!_forceRescan && !isNewBar)

            return;



        RunSriScan(true);

    }



    private void RequestRescan()

    {

        _forceRescan = true;



        // 버튼 클릭 시 다음 틱을 기다리지 않고 즉시 재스캔

        RunSriScan(true);

    }



    private void HandleAutoExtendOnNewBar(DateTime curBar)

    {

        if (!_autoExtend)

            return;



        if (!HasRangeVLines())

            return;



        if (!ReadRange(out var rStart, out var rEnd))

            return;



        if (curBar >= rEnd)

        {

            DateTime newEnd = curBar.AddSeconds(SriTf.Seconds(InpScanTF) * 2);

            UpdateRangeEnd(newEnd);



            if (InpDebug)

                Print($"[SRI] 자동 확장: 종료선 → {TimeFmt(newEnd)}");

        }

    }



    private void RunSriScan(bool force)

    {

        _forceRescan = false;



        if (Bars == null || Bars.Count < 3)

            return;



        bool isRange = ReadRange(out var rStart, out var rEnd);



        var scanBars = LoadScanBars(isRange, rStart, rEnd);



        if (scanBars.Count < 3)

        {

            CleanupSriObjects(true);

            return;

        }



        CleanupSriObjects(true);



        SriScanResult result = ScanAll(scanBars);



        bool expired = isRange && IsRangeExpired(rEnd);



        DateTime tRight = isRange

            ? BoxRightTime(rStart, rEnd)

            : BoxRightTime();



        if (expired)

            DrawExpiredMarker(rEnd);



        if (_showFVG)

            DrawFVG(result.Fvgs, tRight);



        if (_showIFVG)

            DrawIFVG(result.Ifvgs, tRight);



        if (_showCISD)

            DrawCISD(result.Cisds, tRight);



        CheckAlerts(result.Fvgs, result.Ifvgs, result.Cisds, isRange, rStart, rEnd);



        DateTime curBar = Bars.OpenTimes[Bars.Count - 1];

        CheckExpiredAlert(expired, rEnd, curBar);



        if (InpDebug)

        {

            Print(

                $"[SRI] Rescan 완료. Range={isRange}, Bars={scanBars.Count}, " +

                $"FVG={result.Fvgs.Count}, IFVG={result.Ifvgs.Count}, CISD={result.Cisds.Count}, " +

                $"Start={(isRange ? TimeFmt(rStart) : "-")}, End={(isRange ? TimeFmt(rEnd) : "-")}"

            );

        }

    }



    protected override void OnDestroy()

    {

        RemoveButtons();

        CleanupSriObjects(false);

        DeleteRangeVLines();

    }

}
