using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LyndonMagdaelProject1
{
    public abstract class Recognizer
    {
        public string patternName { get; set; }
        public int patternSize { get; set; }

        // List of indices where this pattern was detected
        public List<int> patternIndices { get; set; }

        public Recognizer(string patternName, int patternSize)
        {
            this.patternName = patternName;
            this.patternSize = patternSize;

            patternIndices = new List<int>();
        }

        /// <summary>
        /// Clears past detections before rescanning.
        /// </summary>
        public void Clear()
        {
            patternIndices.Clear();
        }

        /// <summary>
        /// Each recognizer must implement this to detect a pattern
        /// in a sliding window of SmartCandlesticks.
        /// lscs.Count == patternSize when called.
        /// </summary>
        public abstract bool recognize(List<aSmartCandlestick> lscs);
    }

}
