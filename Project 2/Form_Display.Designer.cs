namespace LyndonMagdaelProject1
{
    partial class Form_Display
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.openFileDialog_fileSelector = new System.Windows.Forms.OpenFileDialog();
            this.chart_OHLCV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dateTimePicker_StartDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_EndDate = new System.Windows.Forms.DateTimePicker();
            this.label_StartDate = new System.Windows.Forms.Label();
            this.button_Refresh = new System.Windows.Forms.Button();
            this.label_EndDate = new System.Windows.Forms.Label();
            this.button_Simulate = new System.Windows.Forms.Button();
            this.timer_Ticker = new System.Windows.Forms.Timer(this.components);
            this.comboBox_CandleType = new System.Windows.Forms.ComboBox();
            this.hScrollBar_TickSpeed = new System.Windows.Forms.HScrollBar();
            this.textBox_TickSpeed = new System.Windows.Forms.TextBox();
            this.label_tickSpeed = new System.Windows.Forms.Label();
            this.label_ComboboxPattern = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chart_OHLCV)).BeginInit();
            this.SuspendLayout();
            // 
            // openFileDialog_fileSelector
            // 
            this.openFileDialog_fileSelector.DefaultExt = "csv";
            this.openFileDialog_fileSelector.FileName = "ABBV-Day.csv";
            this.openFileDialog_fileSelector.Filter = "All Files|*.csv|Daily|*-Day.csv|Weekly|*-Week.csv|Monthly|*-Month.csv";
            this.openFileDialog_fileSelector.InitialDirectory = ".../Stock Data";
            this.openFileDialog_fileSelector.Multiselect = true;
            this.openFileDialog_fileSelector.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog_fileSelector_FileOk);
            // 
            // chart_OHLCV
            // 
            chartArea1.Name = "ChartArea_OHLC";
            chartArea2.AlignWithChartArea = "ChartArea_OHLC";
            chartArea2.Name = "ChartArea_Volume";
            this.chart_OHLCV.ChartAreas.Add(chartArea1);
            this.chart_OHLCV.ChartAreas.Add(chartArea2);
            this.chart_OHLCV.Location = new System.Drawing.Point(9, 12);
            this.chart_OHLCV.Name = "chart_OHLCV";
            series1.ChartArea = "ChartArea_OHLC";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series1.CustomProperties = "PriceDownColor=Red, PriceUpColor=0\\, 192\\, 0, PointWidth=0.55";
            series1.IsXValueIndexed = true;
            series1.Name = "Series_OHLC";
            series1.XValueMember = "Date";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series1.YValueMembers = "High,Low,Open,Close";
            series1.YValuesPerPoint = 4;
            series2.ChartArea = "ChartArea_Volume";
            series2.IsXValueIndexed = true;
            series2.Name = "Series_Volume";
            series2.XValueMember = "Date";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series2.YValueMembers = "Volume";
            this.chart_OHLCV.Series.Add(series1);
            this.chart_OHLCV.Series.Add(series2);
            this.chart_OHLCV.Size = new System.Drawing.Size(1404, 411);
            this.chart_OHLCV.TabIndex = 2;
            this.chart_OHLCV.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "Title goes here!";
            this.chart_OHLCV.Titles.Add(title1);
            // 
            // dateTimePicker_StartDate
            // 
            this.dateTimePicker_StartDate.Location = new System.Drawing.Point(768, 498);
            this.dateTimePicker_StartDate.Name = "dateTimePicker_StartDate";
            this.dateTimePicker_StartDate.Size = new System.Drawing.Size(289, 22);
            this.dateTimePicker_StartDate.TabIndex = 3;
            this.dateTimePicker_StartDate.Value = new System.DateTime(2023, 3, 24, 0, 0, 0, 0);
            // 
            // dateTimePicker_EndDate
            // 
            this.dateTimePicker_EndDate.Location = new System.Drawing.Point(1135, 498);
            this.dateTimePicker_EndDate.Name = "dateTimePicker_EndDate";
            this.dateTimePicker_EndDate.Size = new System.Drawing.Size(278, 22);
            this.dateTimePicker_EndDate.TabIndex = 4;
            this.dateTimePicker_EndDate.Value = new System.DateTime(2023, 4, 24, 0, 0, 0, 0);
            // 
            // label_StartDate
            // 
            this.label_StartDate.AutoSize = true;
            this.label_StartDate.Location = new System.Drawing.Point(693, 503);
            this.label_StartDate.Name = "label_StartDate";
            this.label_StartDate.Size = new System.Drawing.Size(69, 16);
            this.label_StartDate.TabIndex = 5;
            this.label_StartDate.Text = "Start Date:";
            // 
            // button_Refresh
            // 
            this.button_Refresh.Location = new System.Drawing.Point(775, 429);
            this.button_Refresh.Name = "button_Refresh";
            this.button_Refresh.Size = new System.Drawing.Size(638, 37);
            this.button_Refresh.TabIndex = 6;
            this.button_Refresh.Text = "Refresh";
            this.button_Refresh.UseVisualStyleBackColor = true;
            this.button_Refresh.Click += new System.EventHandler(this.button_Refresh_Click);
            // 
            // label_EndDate
            // 
            this.label_EndDate.AutoSize = true;
            this.label_EndDate.Location = new System.Drawing.Point(1063, 503);
            this.label_EndDate.Name = "label_EndDate";
            this.label_EndDate.Size = new System.Drawing.Size(66, 16);
            this.label_EndDate.TabIndex = 7;
            this.label_EndDate.Text = "End Date:";
            // 
            // button_Simulate
            // 
            this.button_Simulate.Location = new System.Drawing.Point(12, 429);
            this.button_Simulate.Name = "button_Simulate";
            this.button_Simulate.Size = new System.Drawing.Size(757, 37);
            this.button_Simulate.TabIndex = 8;
            this.button_Simulate.Text = "Simulate";
            this.button_Simulate.UseVisualStyleBackColor = true;
            this.button_Simulate.Click += new System.EventHandler(this.button_Simulate_Click);
            // 
            // timer_Ticker
            // 
            this.timer_Ticker.Interval = 1000;
            this.timer_Ticker.Tick += new System.EventHandler(this.timer_Ticker_Tick);
            // 
            // comboBox_CandleType
            // 
            this.comboBox_CandleType.FormattingEnabled = true;
            this.comboBox_CandleType.Location = new System.Drawing.Point(156, 472);
            this.comboBox_CandleType.Name = "comboBox_CandleType";
            this.comboBox_CandleType.Size = new System.Drawing.Size(1257, 24);
            this.comboBox_CandleType.TabIndex = 9;
            this.comboBox_CandleType.SelectedIndexChanged += new System.EventHandler(this.comboBox_CandleType_SelectedIndexChanged);
            // 
            // hScrollBar_TickSpeed
            // 
            this.hScrollBar_TickSpeed.Location = new System.Drawing.Point(145, 499);
            this.hScrollBar_TickSpeed.Maximum = 3009;
            this.hScrollBar_TickSpeed.Minimum = 1;
            this.hScrollBar_TickSpeed.Name = "hScrollBar_TickSpeed";
            this.hScrollBar_TickSpeed.Size = new System.Drawing.Size(372, 26);
            this.hScrollBar_TickSpeed.TabIndex = 10;
            this.hScrollBar_TickSpeed.Value = 1000;
            this.hScrollBar_TickSpeed.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hScrollBar_TickSpeed_Scroll);
            // 
            // textBox_TickSpeed
            // 
            this.textBox_TickSpeed.Location = new System.Drawing.Point(520, 503);
            this.textBox_TickSpeed.Name = "textBox_TickSpeed";
            this.textBox_TickSpeed.Size = new System.Drawing.Size(167, 22);
            this.textBox_TickSpeed.TabIndex = 11;
            // 
            // label_tickSpeed
            // 
            this.label_tickSpeed.AutoSize = true;
            this.label_tickSpeed.Location = new System.Drawing.Point(29, 503);
            this.label_tickSpeed.Name = "label_tickSpeed";
            this.label_tickSpeed.Size = new System.Drawing.Size(113, 16);
            this.label_tickSpeed.TabIndex = 12;
            this.label_tickSpeed.Text = "Tick Speed in MS";
            // 
            // label_ComboboxPattern
            // 
            this.label_ComboboxPattern.AutoSize = true;
            this.label_ComboboxPattern.Location = new System.Drawing.Point(29, 475);
            this.label_ComboboxPattern.Name = "label_ComboboxPattern";
            this.label_ComboboxPattern.Size = new System.Drawing.Size(121, 16);
            this.label_ComboboxPattern.TabIndex = 13;
            this.label_ComboboxPattern.Text = "Combo box Pattern";
            // 
            // Form_Display
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1453, 550);
            this.Controls.Add(this.label_ComboboxPattern);
            this.Controls.Add(this.label_tickSpeed);
            this.Controls.Add(this.textBox_TickSpeed);
            this.Controls.Add(this.hScrollBar_TickSpeed);
            this.Controls.Add(this.comboBox_CandleType);
            this.Controls.Add(this.button_Simulate);
            this.Controls.Add(this.label_EndDate);
            this.Controls.Add(this.button_Refresh);
            this.Controls.Add(this.label_StartDate);
            this.Controls.Add(this.dateTimePicker_EndDate);
            this.Controls.Add(this.dateTimePicker_StartDate);
            this.Controls.Add(this.chart_OHLCV);
            this.Name = "Form_Display";
            this.Text = "Form_Start";
            ((System.ComponentModel.ISupportInitialize)(this.chart_OHLCV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.OpenFileDialog openFileDialog_fileSelector;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_OHLCV;
        private System.Windows.Forms.DateTimePicker dateTimePicker_StartDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_EndDate;
        private System.Windows.Forms.Label label_StartDate;
        private System.Windows.Forms.Button button_Refresh;
        private System.Windows.Forms.Label label_EndDate;
        private System.Windows.Forms.Button button_Simulate;
        private System.Windows.Forms.Timer timer_Ticker;
        private System.Windows.Forms.ComboBox comboBox_CandleType;
        private System.Windows.Forms.HScrollBar hScrollBar_TickSpeed;
        private System.Windows.Forms.TextBox textBox_TickSpeed;
        private System.Windows.Forms.Label label_tickSpeed;
        private System.Windows.Forms.Label label_ComboboxPattern;
    }
}

