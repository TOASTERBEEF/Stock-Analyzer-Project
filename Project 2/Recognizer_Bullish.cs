using LyndonMagdaelProject1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_2
{
    internal class Recognizer_Bullish : Recognizer
    {
        public Recognizer_Bullish() : base("Bullish", 1)
        {

        }

        public override bool recognize(List<aSmartCandlestick> lscs) 
        {
            aSmartCandlestick cs = lscs[0];

            bool isBullish = (cs.isBullish == true) ;
            return isBullish;
        }
    }
}
