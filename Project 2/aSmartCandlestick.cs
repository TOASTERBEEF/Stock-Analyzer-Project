using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyndonMagdaelProject1
{
    public class aSmartCandlestick: aCandlestick
    {
        public aSmartCandlestick() 
        {
            computeInfo();
        }

        public aSmartCandlestick(DateTime date, Decimal open, Decimal high, Decimal low, Decimal close) 
            : base ("", "", date, open, high, low, close, 0) 
        {
            computeInfo();
        }

        public aSmartCandlestick (string test) : base (test) 
        {
            computeInfo();
        }

        /// <summary>
        /// Constructs a smart candlestick from an existing aCandleStick
        /// (copies OHLCV) and then computes smart properties.
        /// </summary>
        /// <param name="candlestick">Base candlestick to copy.</param>
        public aSmartCandlestick(aCandlestick candlestick) : base(candlestick)
        {
            // Base constructor already copies fields, but we explicitly
            // assign again here to be clear and to match your style.
            this.Date = candlestick.Date;
            this.Open = candlestick.Open;
            this.High = candlestick.High;
            this.Low = candlestick.Low;
            this.Close = candlestick.Close;
            this.Volume = candlestick.Volume;

            computeInfo();
        }

        //Copy Constructor for aSmartCandlestick
        public aSmartCandlestick(aSmartCandlestick smartCandlestick) : base(smartCandlestick)
        {
            isBullish = smartCandlestick.isBullish;
            isBearish = smartCandlestick.isBearish;
            isNeutral = smartCandlestick.isNeutral;

            range = smartCandlestick.range;
            bodyRange = smartCandlestick.bodyRange;
            upperTailRange = smartCandlestick.upperTailRange;
            lowerTailRange = smartCandlestick.lowerTailRange;
            topOfBody = smartCandlestick.topOfBody;
            bottomOfBody = smartCandlestick.bottomOfBody;

            // Copy pattern flags as well
            isDoji = smartCandlestick.isDoji;
            isDragonflyDoji = smartCandlestick.isDragonflyDoji;
            isGravestoneDoji = smartCandlestick.isGravestoneDoji;

            isMarubozu = smartCandlestick.isMarubozu;
            isBullishMarubozu = smartCandlestick.isBullishMarubozu;
            isBearishMarubozu = smartCandlestick.isBearishMarubozu;

            isHammer = smartCandlestick.isHammer;
            isBullishHammer = smartCandlestick.isBullishHammer;
            isBearishHammer = smartCandlestick.isBearishHammer;

            isInvertedHammer = smartCandlestick.isInvertedHammer;
            isBullishInvertedHammer = smartCandlestick.isBullishInvertedHammer;
            isBearishInvertedHammer = smartCandlestick.isBearishInvertedHammer;
        }


        public void computeInfo() 
        {
            isBullish = Close > Open;
            isBearish = Open > Close;
            isNeutral = Open == Close;

            topOfBody = Math.Max(Open, Close);
            bottomOfBody = Math.Min(Open, Close);
            range = High - Low;
            bodyRange = Math.Abs(topOfBody - bottomOfBody);
            upperTailRange = High - topOfBody;
            lowerTailRange = bottomOfBody - Low;



            isDoji = false;
            isDragonflyDoji = false;
            isGravestoneDoji = false;

            isMarubozu = false;
            isBullishMarubozu = false;
            isBearishMarubozu = false;

            isHammer = false;
            isBullishHammer = false;
            isBearishHammer = false;

            isInvertedHammer = false;
            isBullishInvertedHammer = false;
            isBearishInvertedHammer = false;
        }

        public Boolean isBullish;
        public Boolean isBearish;
        public Boolean isNeutral;

        public Decimal range { get; set; }
        public Decimal bodyRange { get; set; }
        public Decimal upperTailRange { get; set; }
        public Decimal lowerTailRange { get; set; }
        public Decimal topOfBody { get; set; }
        public Decimal bottomOfBody { get; set; }

        // ====== 1-candle pattern flags (isPatternName) ======

        // Doji family
        public Boolean isDoji;
        public Boolean isDragonflyDoji;
        public Boolean isGravestoneDoji;

        // Marubozu family
        public Boolean isMarubozu;
        public Boolean isBullishMarubozu;
        public Boolean isBearishMarubozu;

        // Hammer family
        public Boolean isHammer;
        public Boolean isBullishHammer;
        public Boolean isBearishHammer;

        // Inverted Hammer family
        public Boolean isInvertedHammer;
        public Boolean isBullishInvertedHammer;
        public Boolean isBearishInvertedHammer;


    }
}
