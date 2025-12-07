using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyndonMagdaelProject1
{
    public class Recognizer_Marubozus: Recognizer
    {
        public Recognizer_Marubozus() : base("Marubozus", 1)
        {
        }
        public override bool recognize(List<aSmartCandlestick> lscs)
        {
            aSmartCandlestick cs = lscs[0];

            // Guard against malformed candles (zero range produces false positives)
            if (cs.range <= 0)
                return false;

            // ---- MARUBOZU DEFINITION ----
            //
            // A Marubozu is a candle with:
            //  - No (or extremely small) wicks
            //  - Body is most of the candle's total range
            //
            // Bullish Marubozu:
            //      Open = Low, Close = High
            //
            // Bearish Marubozu:
            //      Open = High, Close = Low
            //
            // We allow a small tolerance (5%) for real-world chart data.

            decimal tolerance = cs.range * 0.05m;

            bool noUpperShadow = cs.upperTailRange <= tolerance;
            bool noLowerShadow = cs.lowerTailRange <= tolerance;

            bool largeBody = cs.bodyRange >= cs.range * 0.90m;

            bool bullish = noUpperShadow && noLowerShadow && largeBody && cs.Close > cs.Open;
            bool bearish = noUpperShadow && noLowerShadow && largeBody && cs.Open > cs.Close;

            cs.isMarubozu = bullish || bearish;
            cs.isBullishMarubozu = bullish;
            cs.isBearishMarubozu = bearish;

            return cs.isMarubozu;
        }
    }
       
}
