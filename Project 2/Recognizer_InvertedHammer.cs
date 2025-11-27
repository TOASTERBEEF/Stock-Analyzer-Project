using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyndonMagdaelProject1
{
    public class Recognizer_InvertedHammer: Recognizer
    {
        public Recognizer_InvertedHammer() : base("Inverted Hammer", 1)
        {
        }
        public override bool recognize(List<aSmartCandlestick> lscs)
        {
            aSmartCandlestick cs = lscs[0];

            // ---- INVERTED HAMMER DEFINITION ----
            //
            // - Small real body near the bottom of the candle
            // - Long upper shadow (at least 2x the size of the body)
            // - Small or nonexistent lower shadow
            // - Can be bullish or bearish

            bool smallBody = cs.bodyRange <= cs.range * 0.3m;

            bool longUpperShadow = cs.upperTailRange >= cs.bodyRange * 2;

            bool smallLowerShadow = cs.lowerTailRange <= cs.range * 0.1m;

            bool isInvertedHammer = smallBody && longUpperShadow && smallLowerShadow;

            return isInvertedHammer;
        }
    }
    }

