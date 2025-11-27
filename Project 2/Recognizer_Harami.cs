using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyndonMagdaelProject1
{
    internal class Recognizer_Harami:Recognizer
    {
        public Recognizer_Harami() : base("Harami", 2)
        {
        }
        public override bool recognize(List<aSmartCandlestick> lscs)
        {
            // Harami is a 2-candle pattern. Ensure we have 2 candles:
            if (lscs.Count < 2)
                return false;

            aSmartCandlestick prev = lscs[0];   // Larger candle (day 1)
            aSmartCandlestick curr = lscs[1];   // Smaller candle (day 2)

            // ---- HARAMI DEFINITION ----
            //
            // Day 1: A long candle (bullish or bearish)
            // Day 2: A small candle entirely inside the real body of day 1
            //
            // BULLISH HARAMI:
            //      Day 1 = Bearish (open > close)
            //      Day 2 = Bullish (close > open)
            //
            // BEARISH HARAMI:
            //      Day 1 = Bullish
            //      Day 2 = Bearish
            //
            // Body of day 2 must be "inside" body of day 1.

            bool isInsideBody =
                curr.topOfBody <= prev.topOfBody &&
                curr.bottomOfBody >= prev.bottomOfBody;

            bool smallBody = curr.bodyRange <= prev.bodyRange * 0.5m;

            bool oppositeColor =
                (prev.isBullish && curr.isBearish) ||
                (prev.isBearish && curr.isBullish);

            bool isHarami = isInsideBody && smallBody && oppositeColor;

            return isHarami;
        }
    }
    }

