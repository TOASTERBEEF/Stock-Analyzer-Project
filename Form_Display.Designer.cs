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
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.openFileDialog_fileSelector = new System.Windows.Forms.OpenFileDialog();
            this.button_fileSelector = new System.Windows.Forms.Button();
            this.dataGridView_OHLCV = new System.Windows.Forms.DataGridView();
            this.dateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.openDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.highDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lowDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.closeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.volumeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aCandlestickBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.chart_OHLCV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dateTimePicker_StartDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_EndDate = new System.Windows.Forms.DateTimePicker();
            this.label_StartDate = new System.Windows.Forms.Label();
            this.button_Refresh = new System.Windows.Forms.Button();
            this.label_EndDate = new System.Windows.Forms.Label();
            this.label_Ticker = new System.Windows.Forms.Label();
            this.label_ChoosenTicker = new System.Windows.Forms.Label();
            this.label_Period = new System.Windows.Forms.Label();
            this.label_ChoosenPeriod = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_OHLCV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCandlestickBindingSource)).BeginInit();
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
            // button_fileSelector
            // 
            this.button_fileSelector.Location = new System.Drawing.Point(634, 3);
            this.button_fileSelector.Name = "button_fileSelector";
            this.button_fileSelector.Size = new System.Drawing.Size(111, 32);
            this.button_fileSelector.TabIndex = 0;
            this.button_fileSelector.Text = "Load Ticker";
            this.button_fileSelector.UseVisualStyleBackColor = true;
            this.button_fileSelector.Click += new System.EventHandler(this.button_fileSelector_Click);
            // 
            // dataGridView_OHLCV
            // 
            this.dataGridView_OHLCV.AllowUserToAddRows = false;
            this.dataGridView_OHLCV.AutoGenerateColumns = false;
            this.dataGridView_OHLCV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_OHLCV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dateDataGridViewTextBoxColumn,
            this.openDataGridViewTextBoxColumn,
            this.highDataGridViewTextBoxColumn,
            this.lowDataGridViewTextBoxColumn,
            this.closeDataGridViewTextBoxColumn,
            this.volumeDataGridViewTextBoxColumn});
            this.dataGridView_OHLCV.DataSource = this.aCandlestickBindingSource;
            this.dataGridView_OHLCV.Location = new System.Drawing.Point(12, 3);
            this.dataGridView_OHLCV.Name = "dataGridView_OHLCV";
            this.dataGridView_OHLCV.RowHeadersWidth = 51;
            this.dataGridView_OHLCV.RowTemplate.Height = 24;
            this.dataGridView_OHLCV.Size = new System.Drawing.Size(616, 163);
            this.dataGridView_OHLCV.TabIndex = 1;
            // 
            // dateDataGridViewTextBoxColumn
            // 
            this.dateDataGridViewTextBoxColumn.DataPropertyName = "Date";
            this.dateDataGridViewTextBoxColumn.HeaderText = "Date";
            this.dateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dateDataGridViewTextBoxColumn.Name = "dateDataGridViewTextBoxColumn";
            this.dateDataGridViewTextBoxColumn.Width = 125;
            // 
            // openDataGridViewTextBoxColumn
            // 
            this.openDataGridViewTextBoxColumn.DataPropertyName = "Open";
            this.openDataGridViewTextBoxColumn.HeaderText = "Open";
            this.openDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.openDataGridViewTextBoxColumn.Name = "openDataGridViewTextBoxColumn";
            this.openDataGridViewTextBoxColumn.Width = 125;
            // 
            // highDataGridViewTextBoxColumn
            // 
            this.highDataGridViewTextBoxColumn.DataPropertyName = "High";
            this.highDataGridViewTextBoxColumn.HeaderText = "High";
            this.highDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.highDataGridViewTextBoxColumn.Name = "highDataGridViewTextBoxColumn";
            this.highDataGridViewTextBoxColumn.Width = 125;
            // 
            // lowDataGridViewTextBoxColumn
            // 
            this.lowDataGridViewTextBoxColumn.DataPropertyName = "Low";
            this.lowDataGridViewTextBoxColumn.HeaderText = "Low";
            this.lowDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.lowDataGridViewTextBoxColumn.Name = "lowDataGridViewTextBoxColumn";
            this.lowDataGridViewTextBoxColumn.Width = 125;
            // 
            // closeDataGridViewTextBoxColumn
            // 
            this.closeDataGridViewTextBoxColumn.DataPropertyName = "Close";
            this.closeDataGridViewTextBoxColumn.HeaderText = "Close";
            this.closeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.closeDataGridViewTextBoxColumn.Name = "closeDataGridViewTextBoxColumn";
            this.closeDataGridViewTextBoxColumn.Width = 125;
            // 
            // volumeDataGridViewTextBoxColumn
            // 
            this.volumeDataGridViewTextBoxColumn.DataPropertyName = "Volume";
            this.volumeDataGridViewTextBoxColumn.HeaderText = "Volume";
            this.volumeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.volumeDataGridViewTextBoxColumn.Name = "volumeDataGridViewTextBoxColumn";
            this.volumeDataGridViewTextBoxColumn.Width = 125;
            // 
            // aCandlestickBindingSource
            // 
            this.aCandlestickBindingSource.DataSource = typeof(LyndonMagdaelProject1.aCandlestick);
            // 
            // chart_OHLCV
            // 
            chartArea1.Name = "ChartArea_OHLC";
            chartArea2.AlignWithChartArea = "ChartArea_OHLC";
            chartArea2.Name = "ChartArea_Volume";
            this.chart_OHLCV.ChartAreas.Add(chartArea1);
            this.chart_OHLCV.ChartAreas.Add(chartArea2);
            legend1.Name = "Legend1";
            this.chart_OHLCV.Legends.Add(legend1);
            this.chart_OHLCV.Location = new System.Drawing.Point(12, 172);
            this.chart_OHLCV.Name = "chart_OHLCV";
            series1.ChartArea = "ChartArea_OHLC";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series1.CustomProperties = "PriceDownColor=Red, PriceUpColor=0\\, 192\\, 0, PointWidth=0.55";
            series1.IsXValueIndexed = true;
            series1.Legend = "Legend1";
            series1.Name = "Series_OHLC";
            series1.XValueMember = "Date";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series1.YValueMembers = "High,Low,Open,Close";
            series1.YValuesPerPoint = 4;
            series2.ChartArea = "ChartArea_Volume";
            series2.IsXValueIndexed = true;
            series2.Legend = "Legend1";
            series2.Name = "Series_Volume";
            series2.XValueMember = "Date";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series2.YValueMembers = "Volume";
            this.chart_OHLCV.Series.Add(series1);
            this.chart_OHLCV.Series.Add(series2);
            this.chart_OHLCV.Size = new System.Drawing.Size(1276, 279);
            this.chart_OHLCV.TabIndex = 2;
            this.chart_OHLCV.Text = "chart1";
            // 
            // dateTimePicker_StartDate
            // 
            this.dateTimePicker_StartDate.Location = new System.Drawing.Point(728, 41);
            this.dateTimePicker_StartDate.Name = "dateTimePicker_StartDate";
            this.dateTimePicker_StartDate.Size = new System.Drawing.Size(256, 22);
            this.dateTimePicker_StartDate.TabIndex = 3;
            this.dateTimePicker_StartDate.Value = new System.DateTime(2023, 3, 24, 0, 0, 0, 0);
            // 
            // dateTimePicker_EndDate
            // 
            this.dateTimePicker_EndDate.Location = new System.Drawing.Point(728, 90);
            this.dateTimePicker_EndDate.Name = "dateTimePicker_EndDate";
            this.dateTimePicker_EndDate.Size = new System.Drawing.Size(256, 22);
            this.dateTimePicker_EndDate.TabIndex = 4;
            this.dateTimePicker_EndDate.Value = new System.DateTime(2023, 4, 24, 0, 0, 0, 0);
            // 
            // label_StartDate
            // 
            this.label_StartDate.AutoSize = true;
            this.label_StartDate.Location = new System.Drawing.Point(634, 41);
            this.label_StartDate.Name = "label_StartDate";
            this.label_StartDate.Size = new System.Drawing.Size(69, 16);
            this.label_StartDate.TabIndex = 5;
            this.label_StartDate.Text = "Start Date:";
            // 
            // button_Refresh
            // 
            this.button_Refresh.Location = new System.Drawing.Point(751, 3);
            this.button_Refresh.Name = "button_Refresh";
            this.button_Refresh.Size = new System.Drawing.Size(109, 32);
            this.button_Refresh.TabIndex = 6;
            this.button_Refresh.Text = "Refresh";
            this.button_Refresh.UseVisualStyleBackColor = true;
            this.button_Refresh.Click += new System.EventHandler(this.button_Refresh_Click);
            // 
            // label_EndDate
            // 
            this.label_EndDate.AutoSize = true;
            this.label_EndDate.Location = new System.Drawing.Point(637, 90);
            this.label_EndDate.Name = "label_EndDate";
            this.label_EndDate.Size = new System.Drawing.Size(66, 16);
            this.label_EndDate.TabIndex = 7;
            this.label_EndDate.Text = "End Date:";
            // 
            // label_Ticker
            // 
            this.label_Ticker.AutoSize = true;
            this.label_Ticker.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Ticker.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label_Ticker.Location = new System.Drawing.Point(1118, 3);
            this.label_Ticker.Name = "label_Ticker";
            this.label_Ticker.Size = new System.Drawing.Size(97, 32);
            this.label_Ticker.TabIndex = 8;
            this.label_Ticker.Text = "Ticker";
            this.label_Ticker.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_ChoosenTicker
            // 
            this.label_ChoosenTicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ChoosenTicker.Location = new System.Drawing.Point(1023, 41);
            this.label_ChoosenTicker.Name = "label_ChoosenTicker";
            this.label_ChoosenTicker.Size = new System.Drawing.Size(184, 29);
            this.label_ChoosenTicker.TabIndex = 9;
            this.label_ChoosenTicker.Text = "Choosen Ticker";
            this.label_ChoosenTicker.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label_Period
            // 
            this.label_Period.AutoSize = true;
            this.label_Period.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Period.Location = new System.Drawing.Point(1118, 74);
            this.label_Period.Name = "label_Period";
            this.label_Period.Size = new System.Drawing.Size(103, 32);
            this.label_Period.TabIndex = 10;
            this.label_Period.Text = "Period";
            // 
            // label_ChoosenPeriod
            // 
            this.label_ChoosenPeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ChoosenPeriod.Location = new System.Drawing.Point(1079, 106);
            this.label_ChoosenPeriod.Name = "label_ChoosenPeriod";
            this.label_ChoosenPeriod.Size = new System.Drawing.Size(188, 29);
            this.label_ChoosenPeriod.TabIndex = 11;
            this.label_ChoosenPeriod.Text = "Choosen Period";
            this.label_ChoosenPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form_Start
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1342, 550);
            this.Controls.Add(this.label_ChoosenPeriod);
            this.Controls.Add(this.label_Period);
            this.Controls.Add(this.label_ChoosenTicker);
            this.Controls.Add(this.label_Ticker);
            this.Controls.Add(this.label_EndDate);
            this.Controls.Add(this.button_Refresh);
            this.Controls.Add(this.label_StartDate);
            this.Controls.Add(this.dateTimePicker_EndDate);
            this.Controls.Add(this.dateTimePicker_StartDate);
            this.Controls.Add(this.chart_OHLCV);
            this.Controls.Add(this.dataGridView_OHLCV);
            this.Controls.Add(this.button_fileSelector);
            this.Name = "Form_Start";
            this.Text = "Form_Start";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_OHLCV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCandlestickBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_OHLCV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.OpenFileDialog openFileDialog_fileSelector;
        private System.Windows.Forms.Button button_fileSelector;
        private System.Windows.Forms.DataGridView dataGridView_OHLCV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_OHLCV;
        private System.Windows.Forms.DateTimePicker dateTimePicker_StartDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_EndDate;
        private System.Windows.Forms.Label label_StartDate;
        private System.Windows.Forms.Button button_Refresh;
        private System.Windows.Forms.Label label_EndDate;
        private System.Windows.Forms.BindingSource aCandlestickBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn openDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn highDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lowDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn closeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn volumeDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label_Ticker;
        private System.Windows.Forms.Label label_ChoosenTicker;
        private System.Windows.Forms.Label label_Period;
        private System.Windows.Forms.Label label_ChoosenPeriod;
    }
}

