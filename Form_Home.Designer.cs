namespace LyndonMagdaelProject1
{
    partial class Form_Home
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
            this.label_startDate = new System.Windows.Forms.Label();
            this.dateTimePicker_startDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_endDate = new System.Windows.Forms.DateTimePicker();
            this.label_endDate = new System.Windows.Forms.Label();
            this.button_loadTickers = new System.Windows.Forms.Button();
            this.openFileDialog_fileSelector = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // label_startDate
            // 
            this.label_startDate.AutoSize = true;
            this.label_startDate.Location = new System.Drawing.Point(20, 33);
            this.label_startDate.Name = "label_startDate";
            this.label_startDate.Size = new System.Drawing.Size(72, 16);
            this.label_startDate.TabIndex = 0;
            this.label_startDate.Text = "Start Date: ";
            // 
            // dateTimePicker_startDate
            // 
            this.dateTimePicker_startDate.Location = new System.Drawing.Point(98, 27);
            this.dateTimePicker_startDate.Name = "dateTimePicker_startDate";
            this.dateTimePicker_startDate.Size = new System.Drawing.Size(257, 22);
            this.dateTimePicker_startDate.TabIndex = 1;
            this.dateTimePicker_startDate.Value = new System.DateTime(2023, 3, 24, 0, 0, 0, 0);
            // 
            // dateTimePicker_endDate
            // 
            this.dateTimePicker_endDate.Location = new System.Drawing.Point(698, 28);
            this.dateTimePicker_endDate.Name = "dateTimePicker_endDate";
            this.dateTimePicker_endDate.Size = new System.Drawing.Size(239, 22);
            this.dateTimePicker_endDate.TabIndex = 2;
            this.dateTimePicker_endDate.Value = new System.DateTime(2023, 4, 24, 0, 0, 0, 0);
            // 
            // label_endDate
            // 
            this.label_endDate.AutoSize = true;
            this.label_endDate.Location = new System.Drawing.Point(629, 34);
            this.label_endDate.Name = "label_endDate";
            this.label_endDate.Size = new System.Drawing.Size(63, 16);
            this.label_endDate.TabIndex = 3;
            this.label_endDate.Text = "End Date";
            // 
            // button_loadTickers
            // 
            this.button_loadTickers.Location = new System.Drawing.Point(439, 28);
            this.button_loadTickers.Name = "button_loadTickers";
            this.button_loadTickers.Size = new System.Drawing.Size(114, 23);
            this.button_loadTickers.TabIndex = 4;
            this.button_loadTickers.Text = "Load Stock";
            this.button_loadTickers.UseVisualStyleBackColor = true;
            this.button_loadTickers.Click += new System.EventHandler(this.button_loadStock_Click);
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
            // Form_Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 91);
            this.Controls.Add(this.button_loadTickers);
            this.Controls.Add(this.label_endDate);
            this.Controls.Add(this.dateTimePicker_endDate);
            this.Controls.Add(this.dateTimePicker_startDate);
            this.Controls.Add(this.label_startDate);
            this.Name = "Form_Home";
            this.Text = "Form_Home";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_startDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_startDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_endDate;
        private System.Windows.Forms.Label label_endDate;
        private System.Windows.Forms.Button button_loadTickers;
        private System.Windows.Forms.OpenFileDialog openFileDialog_fileSelector;
    }
}