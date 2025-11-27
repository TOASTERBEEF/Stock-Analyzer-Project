using LyndonMagdaelProject1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_2
{
    public partial class Form_Home : Form
    {
        public Form_Home()
        {
            InitializeComponent();
        }


        private void button_loadTickers_Click(object sender, EventArgs e)
        {
            openFileDialog_fileSelector.ShowDialog();
        }

        private void openFileDialog_fileSelector_FileOk(object sender, CancelEventArgs e)
        {
            //This loop reads each file path given
            foreach (string path in openFileDialog_fileSelector.FileNames)
            {
                //This will create a new instance of Form_Display with the given start and end dates
                Form_Display newform = new Form_Display(path,dateTimePicker_startDate.Value, dateTimePicker_endDate.Value);

                //These two lines will set the title of the Form_Display to the file name of the path given and then show the form 
                newform.Text = Path.GetFileName(path);
                newform.Show();
            }
        }
    }
}
