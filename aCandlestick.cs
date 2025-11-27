using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyndonMagdaelProject1
{
    public class aCandlestick
    {
        //All the properties of a candlestick except for log return and sector
        public string Ticker { get; set; }
        public string Period { get; set; }
        public DateTime Date { get; set;  }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public ulong Volume { get; set; }

        // Thes delimiters are used to separate the candlestick string
        private static char[] delimiters = { ',', '"' };
        /// Default constructor
        public aCandlestick() { }

        /// <summary>
        /// This is the parameterized constructor for a candlestick
        /// </summary>
        /// <param name="ticker"></param>
        /// <param name="period"></param>
        /// <param name="date"></param>
        /// <param name="open"></param>
        /// <param name="high"></param>
        /// <param name="low"></param>
        /// <param name="close"></param>
        /// <param name="volume"></param>
        public aCandlestick(string ticker, string period,DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume) 
        {
            this.Ticker = ticker;
            this.Period = period;
            this.Date = date;
            this.Open = open;
            this.High = high;
            this.Low = low;
            this.Close = close;
            this.Volume = volume;
            
        }

        /// <summary>
        /// This is the copy constructor for a candlestick
        /// </summary>
        /// <param name="otherCandlestick"></param>
        public aCandlestick(aCandlestick otherCandlestick) 
        {
            this.Ticker = otherCandlestick.Ticker;
            this.Period = otherCandlestick.Period;
            this.Date = otherCandlestick.Date;
            this.Open = otherCandlestick.Open;
            this.High = otherCandlestick.High;
            this.Low = otherCandlestick.Low;
            this.Close = otherCandlestick.Close;
            this.Volume = otherCandlestick.Volume;
        }

        /// <summary>
        /// This is the constructor that takes in a string and splits it into the properties of a candlestick. This is used when reading from the ticker file.
        /// </summary>
        /// <param name="line"></param>
        public aCandlestick(String line)
        { 
            CultureInfo provider = CultureInfo.InvariantCulture;
            String[] strings = line.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);//Splits the string into an array of strings 

            //The following lines basically get the properties of the candlestick after splitting the string and converts them from their array of strings to their appropriate data types

            Ticker = strings[0]; //Used for getting the ticker of the stock
            Period = strings[1]; //Used for getting the period of the stock

            //Get the date of the candle stick
            String dateString = strings[2];

            //Grabs the date from the string and specifies the format
            Date = DateTime.ParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            //Grabs the open, high, low, close, and volume from the string and converts them to the appropriate data types
            Open = Math.Round(Convert.ToDecimal(strings[3]),4);
            High = Math.Round(Convert.ToDecimal(strings[4]),4);
            Low = Math.Round(Convert.ToDecimal(strings[5]),4);
            Close = Math.Round(Convert.ToDecimal(strings[6]),4);
            Volume = Convert.ToUInt64(strings[7]);
        }
    }
}
