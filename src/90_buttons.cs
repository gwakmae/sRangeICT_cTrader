using System;
using cAlgo.API;

namespace cAlgo.Indicators;

public partial class SRangeICT
{
    private StackPanel _buttonPanel;

    private Button _btnClear;
    private Button _btnSetRange;
    private Button _btnOnOff;
    private Button _btnFix;
    private Button _btnAuto;
    private Button _btnRefresh;
    private Button _btnFvg;
    private Button _btnIfvg;
    private Button _btnCisd;

    private bool _showFVG = true;
    private bool _showIFVG = true;
    private bool _showCISD = true;
    private bool _autoExtend;
    private bool _fixedMode;
    private bool _forceRescan;
    private bool _allOn = true;

    private void CreateButtons()
    {
        RemoveButtons();

        _showFVG = InpFVGOn;
        _showIFVG = InpIFVGOn;
        _showCISD = InpCISDOn;
        _autoExtend = InpAutoExtendEnd;

        _buttonPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = 10,
            BackgroundColor = Color.Black,
            Opacity = 0.75
        };

        _btnClear = MakeButton("Clear", Color.Red);
        _btnSetRange = MakeButton("SetRa...", Color.DodgerBlue);
        _btnOnOff = MakeButton("ON", Color.Green);
        _btnFix = MakeButton("FIX OFF", Color.DarkSlateGray);
        _btnAuto = MakeButton(_autoExtend ? "AUTO ON" : "AUTO...", _autoExtend ? Color.Green : Color.DarkSlateGray);
        _btnRefresh = MakeButton("Refresh", Color.SteelBlue);
        _btnFvg = MakeButton("FVG", _showFVG ? Color.Green : Color.DarkSlateGray);
        _btnIfvg = MakeButton("IFVG", _showIFVG ? Color.Green : Color.DarkSlateGray);
        _btnCisd = MakeButton("CISD", _showCISD ? Color.Green : Color.DarkSlateGray);

        _btnClear.Click += _ => OnClearClick();
        _btnSetRange.Click += _ => OnSetRangeClick();
        _btnOnOff.Click += _ => OnOnOffClick();
        _btnFix.Click += _ => OnFixClick();
        _btnAuto.Click += _ => OnAutoClick();

        // 핵심 수정:
        // Refresh 클릭 시 다음 틱을 기다리지 않고 즉시 재스캔
        _btnRefresh.Click += _ => RequestRescan();

        _btnFvg.Click += _ =>
        {
            if (!_allOn)
                return;

            _showFVG = !_showFVG;
            UpdateToggle(_btnFvg, _showFVG, "FVG");
            RequestRescan();
        };

        _btnIfvg.Click += _ =>
        {
            if (!_allOn)
                return;

            _showIFVG = !_showIFVG;
            UpdateToggle(_btnIfvg, _showIFVG, "IFVG");
            RequestRescan();
        };

        _btnCisd.Click += _ =>
        {
            if (!_allOn)
                return;

            _showCISD = !_showCISD;
            UpdateToggle(_btnCisd, _showCISD, "CISD");
            RequestRescan();
        };

        _buttonPanel.AddChild(_btnClear);
        _buttonPanel.AddChild(_btnSetRange);
        _buttonPanel.AddChild(_btnOnOff);
        _buttonPanel.AddChild(_btnFix);
        _buttonPanel.AddChild(_btnAuto);
        _buttonPanel.AddChild(_btnRefresh);
        _buttonPanel.AddChild(_btnFvg);
        _buttonPanel.AddChild(_btnIfvg);
        _buttonPanel.AddChild(_btnCisd);

        Chart.AddControl(_buttonPanel);
    }

    private Button MakeButton(string text, Color bg)
    {
        return new Button
        {
            Text = text,
            Width = 62,
            Height = 22,
            Margin = 1,
            BackgroundColor = bg,
            ForegroundColor = Color.White,
            FontSize = 10
        };
    }

    private void UpdateToggle(Button button, bool on, string text)
    {
        if (button == null)
            return;

        button.Text = text;
        button.BackgroundColor = on ? Color.Green : Color.DarkSlateGray;
    }

    private void UpdateModeButtons()
    {
        if (_btnOnOff != null)
        {
            _btnOnOff.Text = _allOn ? "ON" : "OFF";
            _btnOnOff.BackgroundColor = _allOn ? Color.Green : Color.DarkSlateGray;
        }

        if (_btnFix != null)
        {
            _btnFix.Text = _fixedMode ? "FIX ON" : "FIX OFF";
            _btnFix.BackgroundColor = _fixedMode ? Color.Green : Color.DarkSlateGray;
        }

        if (_btnAuto != null)
        {
            _btnAuto.Text = _autoExtend ? "AUTO ON" : "AUTO...";
            _btnAuto.BackgroundColor = _autoExtend ? Color.Green : Color.DarkSlateGray;
        }

        if (_btnFvg != null)
            _btnFvg.BackgroundColor = _allOn && _showFVG ? Color.Green : Color.DarkSlateGray;

        if (_btnIfvg != null)
            _btnIfvg.BackgroundColor = _allOn && _showIFVG ? Color.Green : Color.DarkSlateGray;

        if (_btnCisd != null)
            _btnCisd.BackgroundColor = _allOn && _showCISD ? Color.Green : Color.DarkSlateGray;
    }

    private void OnClearClick()
    {
        CleanupSriObjects(true);
        DeleteRangeVLines();

        RequestRescan();
    }

    private void OnSetRangeClick()
    {
        if (Bars == null || Bars.Count == 0)
            return;

        DateTime tStart = BarTimeAgo(Bars, InpStartBarsAgo);
        DateTime tEnd;

        if (_autoExtend)
        {
            DateTime cur = Bars.OpenTimes[Bars.Count - 1];
            tEnd = cur.AddSeconds(SriTf.Seconds(TimeFrame) * 2);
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

        RequestRescan();
    }

    private void OnOnOffClick()
    {
        _allOn = !_allOn;

        UpdateModeButtons();

        RequestRescan();
    }

    private void OnFixClick()
    {
        _fixedMode = !_fixedMode;

        // FIX ON이면 AUTO OFF
        if (_fixedMode && _autoExtend)
            _autoExtend = false;

        UpdateModeButtons();

        RequestRescan();
    }

    private void OnAutoClick()
    {
        _autoExtend = !_autoExtend;

        // AUTO ON이면 FIX OFF
        if (_autoExtend && _fixedMode)
            _fixedMode = false;

        if (_autoExtend && HasRangeVLines())
        {
            if (Bars != null && Bars.Count > 0)
            {
                DateTime cur = Bars.OpenTimes[Bars.Count - 1];

                // 원본 MQL5는 PERIOD_CURRENT 기준 2봉 뒤
                DateTime newEnd = cur.AddSeconds(SriTf.Seconds(TimeFrame) * 2);
                UpdateRangeEnd(newEnd);
            }
        }

        UpdateModeButtons();

        RequestRescan();
    }

    private DateTime BarTimeAgo(Bars bars, int barsAgo)
    {
        if (bars == null || bars.Count == 0)
            return Server.Time;

        int safeBarsAgo = Math.Max(0, barsAgo);
        int index = bars.Count - 1 - safeBarsAgo;

        if (index < 0)
            index = 0;

        if (index >= bars.Count)
            index = bars.Count - 1;

        return bars.OpenTimes[index];
    }

    private void RemoveButtons()
    {
        if (_buttonPanel == null)
            return;

        try
        {
            Chart.RemoveControl(_buttonPanel);
        }
        catch
        {
        }

        _buttonPanel = null;
    }
}
