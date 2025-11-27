using Project_2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Serialization;
//Sidenote: In the project under additional specifications I only did alternate versions for methods that actually returned something. 
namespace LyndonMagdaelProject1
{
    public partial class Form_Display : Form
    {
        //These two lists are made so that I am able to maintain one list to keep all the candlesticks and the filtered to help cut down the amount of candlesticks according to the dates given. 
        List<aSmartCandlestick> FilteredlistOfCandlesticks;
        List<aSmartCandlestick> OriginallistOfCandlesticks;
        List<aSmartCandlestick> SimulatedlistOfCandlesticks;
        List<Recognizer> ListofRecognizers = new List<Recognizer>();

        int simulationIndex = 0;
        string ticker;

        
        /// <summary>
        /// This is used to create the form window 
        /// </summary>
        public Form_Display()
        {
            InitializeComponent();
            //Added this so that the refresh button is disabled at the start
            button_Refresh.Enabled = false;

        }

        /// <summary>
        /// Default constructer with parameters. This is used to create the form window with the file path and start and end dates given from Form_Home
        /// </summary>
        /// <param name="filePatch"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        public Form_Display(String filePath, DateTime startDate, DateTime endDate)
        {
            InitializeComponent();

            // Prevent scrollbar from producing a zero interval
            hScrollBar_TickSpeed.Minimum = 1;
            if (hScrollBar_TickSpeed.Value < 1) hScrollBar_TickSpeed.Value = 1;

            //This will create a new instance of aCandlestick to avoid null reference errors
            aSmartCandlestick swag = new aSmartCandlestick();

            //This line is used to read the candlestick file given from the file path 
            openFileDialog_fileSelector.FileName = filePath;

            //This will be used to create the title for the chart
            ticker = Path.GetFileNameWithoutExtension(filePath);

            //This will read the candlestick file and create the original list of candlesticks
            refreshDisplay();


            //Sets up the data binding for the tick speed scrollbar and textbox
            textBox_TickSpeed.DataBindings.Add("Text", hScrollBar_TickSpeed, "Value", true, DataSourceUpdateMode.OnPropertyChanged);

            //Sets the date pickers to the given start and end dates from Form_Home
            dateTimePicker_StartDate.Value = startDate;
            dateTimePicker_EndDate.Value = endDate;

            //Enables the refresh button after the data has been read and displayed
            button_Refresh.Enabled = true;

            //Initializes the list of recognizers
            initializeRecognizers();

            // Add each pattern name to the ComboBox
            foreach (Recognizer rec in ListofRecognizers)
            {
                comboBox_CandleType.Items.Add(rec.patternName);
            }

            //Disables the combo box at the start of the program
            comboBox_CandleType.Enabled = false;

        }

        public void initializeRecognizers()
        {
            ListofRecognizers.Clear();
            ListofRecognizers.Add(new Recognizer_Bullish());
            ListofRecognizers.Add(new Recognizer_Bearish());
            ListofRecognizers.Add(new Recognizer_Doji());
            ListofRecognizers.Add(new Recognizer_Marubozus());
            ListofRecognizers.Add(new Recognizer_EngolfingPattern());
            ListofRecognizers.Add(new Recognizer_Hammer());
            ListofRecognizers.Add(new Recognizer_InvertedHammer());
            ListofRecognizers.Add(new Recognizer_Harami());
        }


        /// <summary>
        /// This button is just used to open the file dialog and allow the user to import a file to the program
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_fileSelector_Click(object sender, EventArgs e)
        {
            openFileDialog_fileSelector.ShowDialog(this);
        }


        /// <summary>
        /// This method is used to basically call and run each and all of the functions; This method is used when the user submits a file and then it will be read and used to input the data to all of the graphs and datagrid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void openFileDialog_fileSelector_FileOk(object sender, CancelEventArgs e)
        {
            //Changes the window name to the filepath; Used for testing purposes mainly for my ChoosenPeriod label and I like the look of it
            Text = openFileDialog_fileSelector.FileName;



            //Creates a list of candle sticks based off the ticker file given. 
            OriginallistOfCandlesticks = readCandlestickFile(openFileDialog_fileSelector.FileName);

            //Checks to see if the list is in order from oldest to newest and if it is not then it reverses the list 
            OriginallistOfCandlesticks = ReverseListCheck(OriginallistOfCandlesticks);

            //Sets the startDate & endDate with their values on the screen 
            DateTime startDate = dateTimePicker_StartDate.Value;
            DateTime endDate = dateTimePicker_EndDate.Value;

            //Error checking for valid dates & creates a popup if the dates are invalid 
            if (startDate > endDate)
            {
                MessageBox.Show("Start date must be before or equal to end date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //This changes to the filtering of the list
            FilteredlistOfCandlesticks = FilterCandlesticksByDate(OriginallistOfCandlesticks, startDate, endDate);

            //Error checking to see if filtered list actually has entries or is empty
            if (FilteredlistOfCandlesticks.Count == 0)
            {
                MessageBox.Show("No candlestick data found for the selected date range.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            //This line is used to display the candlesticks on the graphs
            displayStock(FilteredlistOfCandlesticks);

            //Used to enable the button after the file and data has been read and exported to the graph and datagrid
            button_Refresh.Enabled = true;
        }


        /// <summary>
        /// This method uses the ticker file to split the data from the ticker file then call aCandlestick file to split it into different variables
        /// </summary>
        /// <param name="tickerFile"></param>
        /// <returns></returns>
        private List<aSmartCandlestick> readCandlestickFile(string tickerFile)
        {

            //Declare the list of candlesticks
            try
            {
                //Open the text file using streamreader
                String text;
                using (StreamReader reader = new StreamReader(tickerFile))
                {
                    //Read the stream as a string called text.
                    text = reader.ReadToEnd();
                }


                // Split the text into its individual lines
                char[] lineDelimiter = new char[] { '\n' };
                String[] lines = text.Split(lineDelimiter, StringSplitOptions.RemoveEmptyEntries);

                //Preperation for the list of candlesticks
                OriginallistOfCandlesticks = new List<aSmartCandlestick>(lines.Length);

                //Go through each line and construct a candlestick; i=1 skips over the first line and then adds each entry to the list
                for (int i = 1; i < lines.Length; i++)
                {
                    // Get the line that i is on
                    String line = lines[i];
                    // Make a canglestick from that line
                    aSmartCandlestick c = new aSmartCandlestick(line);
                    //Adds that specific candlestick before moving on to the next line
                    OriginallistOfCandlesticks.Add(c);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("The file canceled");
                Console.WriteLine(e.ToString());
            }

            return (OriginallistOfCandlesticks);
        }

        /// <summary>
        /// Refresh function for the click event then calls the refreshDisplay function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_Refresh_Click(object sender, EventArgs e)
        {

            refreshDisplay();

        }

        /// <summary>
        /// This is Version 2 of readCandle Stick 
        /// </summary>
        /// <typeparam name="aCandlestick"></typeparam>
        /// <param name=""></param>
        /// <param name=""></param>
        void readCandlestickFile()
        {
            readCandlestickFile(openFileDialog_fileSelector.FileName);
        }


        /// <summary>
        /// This method will reverse the list if the dates are not organized from oldest to newest
        /// </summary>
        /// <param name="OriginallistofCandlesticks"></param>
        /// <returns></returns>
        public List<aSmartCandlestick> ReverseListCheck(List<aSmartCandlestick> OriginallistofCandlesticks)
        {
            if (OriginallistOfCandlesticks.First().Date > OriginallistOfCandlesticks.Last().Date)
            {
                OriginallistofCandlesticks.Reverse();
            }

            return OriginallistofCandlesticks;
        }


        /// <summary>
        /// Used to filter through the candlesticks given the start and end dates.
        /// </summary>
        /// <param name="OriginallistofCandlesticks"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public List<aSmartCandlestick> FilterCandlesticksByDate(List<aSmartCandlestick> OriginallistofCandlesticks, DateTime startDate, DateTime endDate)
        {
            return OriginallistOfCandlesticks.Where(c => c.Date >= startDate && c.Date <= endDate).ToList();
        }


        /// <summary>
        /// Version 2 of FilterCandlesticksbyDate
        /// </summary>
        void FilterCandlesticksByDate()
        {
            List<aSmartCandlestick> filteredList = FilterCandlesticksByDate(OriginallistOfCandlesticks, dateTimePicker_StartDate.Value, dateTimePicker_EndDate.Value);
        }


        /// <summary>
        /// Below will display the candlestick information onto the graphs and grid; This method will pull from the list of candlesticks and use it as a source for both graphs and datagrid 
        /// </summary>
        /// <param name="listOfCandlesticks"></param>
        public void displayStock(List<aSmartCandlestick> FilteredlistOfCandlesticks)
        {
            //For normalization for chart and making the y-axis look better
            normalizeChart(FilteredlistOfCandlesticks);
            //Used to grab the list of candlesticks then use it as a datasource
            chart_OHLCV.DataSource = FilteredlistOfCandlesticks;
            //Binds the data to the chart
            chart_OHLCV.DataBind();
        }

        /// <summary>
        /// displayStock version 2
        /// </summary>
        /// <param name="FilteredlistOfCandlesticks"></param>
        private void displayStock_v2()
        {
            displayStock(FilteredlistOfCandlesticks);
        }

        /// <summary>
        /// //Normalizes the chart and adjusts the y-axis valeues for the candlestick & bar chart
        /// </summary>
        /// <param name="FilteredlistofCandlesticks"></param>
        public void normalizeChart(List<aSmartCandlestick> FilteredlistofCandlesticks)
        {
            //These two lines will allow us to find the min and max values from the filtered list of candlesticks
            decimal minValue = FilteredlistOfCandlesticks.Min(c => c.Low);
            decimal maxValue = FilteredlistOfCandlesticks.Max(c => c.High);

            //These 3 lines will create padding value that will be used for the graph to help with the y-axis scaling
            decimal padding = (maxValue - minValue) * 0.05m;
            decimal minY = minValue - padding;
            decimal maxY = maxValue + padding;

            //Set the Y-axis minimum and maximum values after adding/subtracting padding to them
            Axis yAxis = chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisY;
            yAxis.Minimum = Math.Floor((double)minY);
            yAxis.Maximum = Math.Ceiling((double)maxY);

        }

        /// <summary>
        /// Version 2 of normalize chart
        /// </summary>
        /// <param name="FilteredlistofCandlesticks"></param>
        private void normalizeChart()
        {
            normalizeChart();
        }

        /// <summary>
        /// //Used to refresh the display and refresh the data; It reintroduces the datasources for both the datagrid and charts.
        /// </summary>
        public void refreshDisplay()
        {
            //Gets the start and endtime from the date pickers
            DateTime startDate_Refresh = dateTimePicker_StartDate.Value;
            DateTime endDate_Refresh = dateTimePicker_EndDate.Value;

            //Error checking to see if the startDate is larger than the end date and if it is then you must input valid dates
            if (startDate_Refresh > endDate_Refresh)
            {
                MessageBox.Show("Start date must be before or equal to end date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //First it filters the list from the original list based on the dates given
            FilteredlistOfCandlesticks = FilterCandlesticksByDate(readCandlestickFile(openFileDialog_fileSelector.FileName), startDate_Refresh, endDate_Refresh);

            //Error checking to see if filtered list actually has entries or is empty
            if (FilteredlistOfCandlesticks.Count == 0)
            {
                MessageBox.Show("No candlestick data found for the selected date range.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Then it displays the stock based on the filtered list
            displayStock(FilteredlistOfCandlesticks);
            SimulatedlistOfCandlesticks = new List<aSmartCandlestick>();

            //Updates the chart title with the ticker and date range
            chart_OHLCV.Titles.Clear();
            chart_OHLCV.Titles.Add(ticker);
            chart_OHLCV.Titles.Add($"From {startDate_Refresh.ToShortDateString()} to {endDate_Refresh.ToShortDateString()}");

        }

        /// <summary>
        /// Version 2 of refresh display
        /// </summary>
        private void refreshDisplay_v2()
        {
            refreshDisplay();
        }

        private void button_Simulate_Click(object sender, EventArgs e)
        {
            refreshDisplay();
            SimulatedlistOfCandlesticks.Clear();
            simulationIndex = 0;

            chart_OHLCV.DataSource = SimulatedlistOfCandlesticks;
            normalizeChart(SimulatedlistOfCandlesticks);

            timer_Ticker.Start();

            //Enables the combo box when simulation starts
            comboBox_CandleType.Enabled = true;

            //comboBox_CandleType.Items.Add(ListofRecognizers);
            annotatePatternMatches(ListofRecognizers[0]);

        }

        private void timer_Ticker_Tick(object sender, EventArgs e)
        {
            timer_Ticker.Stop();

            displayNextSimulatedCandlestick();

            if (SimulatedlistOfCandlesticks.Count < FilteredlistOfCandlesticks.Count)
            {
                timer_Ticker.Start();
            }
        }
        private void displayNextSimulatedCandlestick()
        {
            aSmartCandlestick nextCandlestick = FilteredlistOfCandlesticks[simulationIndex++];

            SimulatedlistOfCandlesticks.Add(nextCandlestick);

            normalizeChart(SimulatedlistOfCandlesticks);
            chart_OHLCV.DataBind();


        }

        /// <summary>
        /// Handles the scrollbar event to adjust the tick speed of the simulation timer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void hScrollBar_TickSpeed_Scroll(object sender, ScrollEventArgs e)
        {
            //Adjust the timer interval based on the scrollbar value
            timer_Ticker.Interval = hScrollBar_TickSpeed.Value;
        }

        private void comboBox_CandleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // First run all recognizers (needed to rebuild indices)
            runRecognizers();

            // Clear old annotations
            chart_OHLCV.Annotations.Clear();

            // Find selected recognizer
            string selected = comboBox_CandleType.SelectedItem.ToString();
            Recognizer chosen = ListofRecognizers
                .First(r => r.patternName == selected);

            // Annotate ONLY this recognizer’s matches
            annotatePatternMatches(chosen);
        }

        private void annotatePatternMatches(Recognizer rec)
        {
            foreach (int index in rec.patternIndices)
            {
                aSmartCandlestick cs = SimulatedlistOfCandlesticks[index];

                double xValue = index + 1; // or index + 0.5 depending on alignment
                double yValue = (double)cs.High;

                // --- LINE ABOVE THE CANDLE ---
                LineAnnotation line = new LineAnnotation();
                line.AxisX = chart_OHLCV.ChartAreas[0].AxisX;
                line.AxisY = chart_OHLCV.ChartAreas[0].AxisY;

                line.X = xValue;         // x-coordinate = date of candle
                line.Y = yValue + 1;     // start just above the candle

                line.Width = 0;
                line.Height = 1.5;       // vertical line pointing down

                line.LineWidth = 2;
                line.LineColor = Color.Red;

                chart_OHLCV.Annotations.Add(line);

                // --- TEXT LABEL ABOVE THE LINE ---
                TextAnnotation text = new TextAnnotation();
                text.AxisX = chart_OHLCV.ChartAreas[0].AxisX;
                text.AxisY = chart_OHLCV.ChartAreas[0].AxisY;

                text.Text = rec.patternName;
                text.Font = new Font("Arial", 8, FontStyle.Bold);
                text.ForeColor = Color.Black;
                text.BackColor = Color.Yellow;

                // position above the line
                text.X = xValue - 0.75;
                text.Y = yValue + 3;

                text.Alignment = ContentAlignment.MiddleCenter;

                chart_OHLCV.Annotations.Add(text);
            }
        }
        private void runRecognizers()
        {
            // Clear existing results
            foreach (Recognizer r in ListofRecognizers)
                r.patternIndices.Clear();

            int n = SimulatedlistOfCandlesticks.Count;

            // Loop through each candle
            for (int i = 0; i < n; i++)
            {
                // Check patterns *in priority order*
                foreach (Recognizer rec in ListofRecognizers)
                {
                    int size = rec.patternSize;

                    // Ensure we have enough candles left
                    if (i + size > n)
                        continue;

                    // Get window of candles
                    List<aSmartCandlestick> window =
                        SimulatedlistOfCandlesticks.GetRange(i, size);

                    // If matched, register and STOP checking lower-priority patterns
                    if (rec.recognize(window))
                    {
                        rec.patternIndices.Add(i);
                        break;     // <- PRIORITY ENFORCED HERE
                    }
                }
            }
        }





    }
}

