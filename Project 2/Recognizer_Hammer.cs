using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyndonMagdaelProject1
{
    public class Recognizer_Hammer : Recognizer
    {
        public Recognizer_Hammer() : base("Hammer", 1)
        {
        }
        public override bool recognize(List<aSmartCandlestick> lscs)
        {
            aSmartCandlestick cs = lscs[0];

            // ---- HAMMER DEFINITION ----
            // 1. Small real body near the top of the range
            // 2. Long lower shadow (at least 2x the body)
            // 3. Very small or nonexistent upper shadow
            // 4. Can be bullish or bearish

            bool smallBody = cs.bodyRange <= cs.range * 0.3m;
            bool longLowerShadow = cs.lowerTailRange >= cs.bodyRange * 2;
            bool smallUpperShadow = cs.upperTailRange <= cs.range * 0.1m;

            bool isHammer = smallBody && longLowerShadow && smallUpperShadow;

            return isHammer;
        }
    }
}
