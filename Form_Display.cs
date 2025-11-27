using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
        private List<aCandlestick> FilteredlistOfCandlesticks;
        private List<aCandlestick> OriginallistOfCandlesticks;

        /// <summary>
        /// This is used to create the form window 
        /// </summary>
        public Form_Display()
        {
            InitializeComponent();
            //Added this so that the refresh button is disabled at the start
            button_Refresh.Enabled = false;

            //These 4 Lines are used to hide the labels at the start of the program
            label_Period.Visible = false;
            label_Ticker.Visible = false;
            label_ChoosenPeriod.Visible = false;
            label_ChoosenTicker.Visible = false;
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

            //These 4 Lines are used to unhide the labels after the file has been read
            label_Period.Visible = true;
            label_Ticker.Visible = true;
            label_ChoosenPeriod.Visible = true;
            label_ChoosenTicker.Visible = true;

            //Sets the labels for the ticker and period
            label_ChoosenTicker.Text = OriginallistOfCandlesticks[0].Ticker;
            label_ChoosenPeriod.Text = choosenPeriod(OriginallistOfCandlesticks); // I created a method to determind the period of the stock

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

            //This line is for adding the data to the datagrid charts
            dataGridView_OHLCV.DataSource = FilteredlistOfCandlesticks;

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
        private List<aCandlestick> readCandlestickFile(string tickerFile)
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
                OriginallistOfCandlesticks = new List<aCandlestick>(lines.Length);

                //Go through each line and construct a candlestick; i=1 skips over the first line and then adds each entry to the list
                for (int i = 1; i < lines.Length; i++)
                {
                    // Get the line that i is on
                    String line = lines[i];
                    // Make a canglestick from that line
                    aCandlestick c = new aCandlestick(line);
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
        public List<aCandlestick> ReverseListCheck(List<aCandlestick> OriginallistofCandlesticks)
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
        public List<aCandlestick> FilterCandlesticksByDate(List<aCandlestick> OriginallistofCandlesticks, DateTime startDate, DateTime endDate)
        {
            return OriginallistOfCandlesticks.Where(c => c.Date >= startDate && c.Date <= endDate).ToList();
        }


        /// <summary>
        /// Version 2 of FilterCandlesticksbyDate
        /// </summary>
        void FilterCandlesticksByDate()
        {
            List<aCandlestick> filteredList= FilterCandlesticksByDate(OriginallistOfCandlesticks, dateTimePicker_StartDate.Value, dateTimePicker_EndDate.Value);
        }


        /// <summary>
        /// Below will display the candlestick information onto the graphs and grid; This method will pull from the list of candlesticks and use it as a source for both graphs and datagrid 
        /// </summary>
        /// <param name="listOfCandlesticks"></param>
        public void displayStock(List<aCandlestick> FilteredlistOfCandlesticks)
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
        public void normalizeChart(List<aCandlestick> FilteredlistofCandlesticks)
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
            FilteredlistOfCandlesticks = FilterCandlesticksByDate(OriginallistOfCandlesticks, startDate_Refresh, endDate_Refresh);

            //Error checking to see if filtered list actually has entries or is empty
            if (FilteredlistOfCandlesticks.Count == 0)
            {
                MessageBox.Show("No candlestick data found for the selected date range.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //Redraws the datagrid
            dataGridView_OHLCV.DataSource = FilteredlistOfCandlesticks;

            displayStock(FilteredlistOfCandlesticks);
        }

        /// <summary>
        /// Version 2 of refresh display
        /// </summary>
        private void refreshDisplay_v2()
        {
            refreshDisplay();
        }

        /// <summary>
        /// Used to determine the period of the stock and then return it as a string
        /// </summary>
        /// <param name="OriginallistofCandlesticks"></param>
        /// <returns></returns>
        private string choosenPeriod(List<aCandlestick> OriginallistofCandlesticks)
        {
            // These lines will check the period based off the candle stick data given and then return the whole word for the label to use
            if (OriginallistOfCandlesticks[1].Period == "D")
            {
                return "Daily";
            }
            else if (OriginallistOfCandlesticks[1].Period == "W")
            {
                return "Weekly";
            }
            else if (OriginallistOfCandlesticks[1].Period == "M")
            {
                return "Monthly";
            }
            else
            {
                return "Unknown Period";
            }
        }
        /// <summary>
        /// Version 2 of choosenPeriod
        /// </summary>
        /// <param name="OriginallistofCandlesticks"></param>
        /// <returns></returns>
        private void choosenPeriod()
        {
            string Period = choosenPeriod(OriginallistOfCandlesticks);
        }
    }
}

