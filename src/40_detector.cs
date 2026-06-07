using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;

namespace cAlgo.Indicators;

public partial class SRangeICT
{
    private bool IsSwingHigh(List<SriBar> r, int idx)
    {
        if (idx - InpCISDLeft < 0) return false;
        if (idx + InpCISDRight >= r.Count) return false;

        double h = r[idx].High;

        for (int j = idx - InpCISDLeft; j <= idx + InpCISDRight; j++)
        {
            if (j == idx) continue;
            if (r[j].High >= h) return false;
        }

        return true;
    }

    private bool IsSwingLow(List<SriBar> r, int idx)
    {
        if (idx - InpCISDLeft < 0) return false;
        if (idx + InpCISDRight >= r.Count) return false;

        double l = r[idx].Low;

        for (int j = idx - InpCISDLeft; j <= idx + InpCISDRight; j++)
        {
            if (j == idx) continue;
            if (r[j].Low <= l) return false;
        }

        return true;
    }

    private int FindBarIdx(List<SriBar> r, DateTime t)
    {
        for (int i = r.Count - 1; i >= 0; i--)
            if (r[i].Time == t)
                return i;

        return -1;
    }

    private bool DetectFVG(List<SriBar> r, int i, out FVGItem item)
    {
        item = null;

        if (i < 2) return false;

        double hL = r[i - 2].High;
        double lL = r[i - 2].Low;
        double hR = r[i].High;
        double lR = r[i].Low;

        double minSize = InpFVGMinPts * Symbol.TickSize;

        if (lR > hL)
        {
            double sz = lR - hL;
            if (InpFVGMinPts > 0 && sz < minSize) return false;

            item = new FVGItem
            {
                TStartBar = r[i - 2].Time,
                TBar = r[i - 1].Time,
                Top = lR,
                Bot = hL,
                IsBull = true
            };

            return true;
        }

        if (hR < lL)
        {
            double sz = lL - hR;
            if (InpFVGMinPts > 0 && sz < minSize) return false;

            item = new FVGItem
            {
                TStartBar = r[i - 2].Time,
                TBar = r[i - 1].Time,
                Top = lL,
                Bot = hR,
                IsBull = false
            };

            return true;
        }

        return false;
    }

    private bool IsMitigated(List<SriBar> r, int fvgEndIdx, FVGItem fvg, out int outIdx)
    {
        outIdx = -1;

        for (int k = fvgEndIdx + 1; k < r.Count; k++)
        {
            if (fvg.IsBull && r[k].Close < fvg.Bot)
            {
                if ((k - fvgEndIdx) < InpIFVGMinBars) return false;
                outIdx = k;
                return true;
            }

            if (!fvg.IsBull && r[k].Close > fvg.Top)
            {
                if ((k - fvgEndIdx) < InpIFVGMinBars) return false;
                outIdx = k;
                return true;
            }
        }

        return false;
    }

    private bool IsInvalidated(List<SriBar> r, int startIdx, double top, double bot, bool isBull)
    {
        int closeBreak = 0;

        for (int k = startIdx; k < r.Count; k++)
        {
            if (isBull)
            {
                if (r[k].High < bot) return true;

                if (r[k].Close < bot)
                {
                    closeBreak++;
                    if (closeBreak >= InpInvalidCount) return true;
                }
            }
            else
            {
                if (r[k].Low > top) return true;

                if (r[k].Close > top)
                {
                    closeBreak++;
                    if (closeBreak >= InpInvalidCount) return true;
                }
            }
        }

        return false;
    }

    private bool IsFVGInvalidated(List<SriBar> r, FVGItem fvg)
    {
        int startIdx = FindBarIdx(r, fvg.TBar);
        if (startIdx < 0) return false;

        return IsInvalidated(r, startIdx + 1, fvg.Top, fvg.Bot, fvg.IsBull);
    }

    private bool IsIFVGInvalidated(List<SriBar> r, IFVGItem ifvg)
    {
        int startIdx = FindBarIdx(r, ifvg.TMitigatedBar);
        if (startIdx < 0) return false;

        return IsInvalidated(r, startIdx + 1, ifvg.Top, ifvg.Bot, ifvg.IsBull);
    }

    private bool IsCISDInvalidated(List<SriBar> r, CISDItem cisd)
    {
        int startIdx = FindBarIdx(r, cisd.TBar);
        if (startIdx < 0) return false;

        return IsInvalidated(r, startIdx + 1, cisd.SwingLevel, cisd.SwingLevel, cisd.IsBull);
    }

    private bool DetectCISD(List<SriBar> r, int i, out CISDItem item)
    {
        item = null;

        int minIdx = InpCISDLeft + InpCISDRight + 1;
        if (i < minIdx) return false;

        double closeNow = r[i].Close;
        double closePrev = r[i - 1].Close;

        int searchFrom = i - 1;
        int searchTo = Math.Max(InpCISDLeft, i - InpCISDLeft - InpCISDRight - 1);

        for (int j = searchFrom; j >= searchTo; j--)
        {
            if (IsSwingHigh(r, j) && closeNow > r[j].High && closePrev <= r[j].High)
            {
                item = new CISDItem
                {
                    TBar = r[i].Time,
                    SwingLevel = r[j].High,
                    IsBull = true
                };

                return true;
            }

            if (IsSwingLow(r, j) && closeNow < r[j].Low && closePrev >= r[j].Low)
            {
                item = new CISDItem
                {
                    TBar = r[i].Time,
                    SwingLevel = r[j].Low,
                    IsBull = false
                };

                return true;
            }
        }

        return false;
    }

    private SriScanResult ScanAll(List<SriBar> r)
    {
        var tmpFvg = new List<FVGItem>();
        var tmpIfvg = new List<IFVGItem>();
        var tmpCisd = new List<CISDItem>();

        for (int i = 2; i < r.Count; i++)
        {
            if (DetectFVG(r, i, out var f))
            {
                if (IsMitigated(r, i, f, out int mitIdx))
                {
                    f.Mitigated = true;

                    tmpIfvg.Add(new IFVGItem
                    {
                        TOriginBar = f.TBar,
                        TMitigatedBar = r[mitIdx].Time,
                        Top = f.Top,
                        Bot = f.Bot,
                        IsBull = !f.IsBull
                    });
                }
                else
                {
                    tmpFvg.Add(f);
                }
            }

            if (DetectCISD(r, i, out var c))
                tmpCisd.Add(c);
        }

        return new SriScanResult
        {
            Fvgs = tmpFvg.Where(x => !IsFVGInvalidated(r, x)).ToList(),
            Ifvgs = tmpIfvg.Where(x => !IsIFVGInvalidated(r, x)).ToList(),
            Cisds = tmpCisd.Where(x => !IsCISDInvalidated(r, x)).ToList()
        };
    }
}
