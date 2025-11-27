using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyndonMagdaelProject1
{
    public class Recognizer_EngolfingPattern : Recognizer
    {
        // Inheritance declared above
        public Recognizer_EngolfingPattern() : base("Engolfing Pattern", 2)
        {
        }

        public override bool recognize(List<aSmartCandlestick> lscs)
        {
            // Must have 2 candles
            aSmartCandlestick prev = lscs[0];
            aSmartCandlestick curr = lscs[1];

            // --- BULLISH ENGULFING ---
            bool bullishEngulf =
                prev.isBearish &&         // previous candle is bearish
                curr.isBullish &&         // current candle is bullish
                curr.Open <= prev.Close &&
                curr.Close >= prev.Open;  // body fully engulfs previous body

            // --- BEARISH ENGULFING ---
            bool bearishEngulf =
                prev.isBullish &&
                curr.isBearish &&
                curr.Open >= prev.Close &&
                curr.Close <= prev.Open;

            bool isEngulf = bullishEngulf || bearishEngulf;

            if (isEngulf)
            {
                // Store index of the LAST candle in the pattern
                patternIndices.Add(1);
            }

            return isEngulf;
        }
    }
}
