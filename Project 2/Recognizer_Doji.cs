using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyndonMagdaelProject1
{
    public class Recognizer_Doji: Recognizer
    {
        public Recognizer_Doji() : base("Doji", 1)
        {
        }

        public override bool recognize(List<aSmartCandlestick> lscs)
        {
            aSmartCandlestick cs = lscs[0];
            if (cs.range == 0)
                return false;

            decimal bodyToRange = cs.bodyRange / cs.range;

            bool isDoji = (bodyToRange <= 0.05m);

            if (!isDoji)
                return false;

            decimal upperToRange = cs.upperTailRange / cs.range;
            decimal lowerToRange = cs.lowerTailRange / cs.range;

            if (lowerToRange > 0.6m)
                patternName = "Dragonfly Doji";

            else if (upperToRange > 0.6m)
                patternName = "Gravestone Doji";

            else
                patternName = "Standard Doji";

            return true;
        }
    }
}
