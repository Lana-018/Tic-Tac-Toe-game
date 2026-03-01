using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test.Resources
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            lbDateByFormating.Text = dateTimePicker1.Value.ToShortDateString();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    lbDateByFormating.Text = dateTimePicker1.Value.ToString("dd-MMM-yyyy");
                    break;
                case 1:
                    lbDateByFormating.Text = dateTimePicker1.Value.ToString("dddd-MMM-yyyy");
                    break;
                case 2:
                    lbDateByFormating.Text = dateTimePicker1.Value.ToString("MM-dd-yyyy");
                    break;
                case 3:
                    lbDateByFormating.Text = dateTimePicker1.Value.ToString("dd/MM/yyyy");
                    break;
                case 4:
                    lbDateByFormating.Text = dateTimePicker1.Value.ToString("dddd,dd-MM-yyyy");
                    break;

            }
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            lbVacationRangeDate.Text = monthCalendar1.SelectionStart.ToShortDateString() +
            Environment.NewLine +
            monthCalendar1.SelectionEnd.ToShortDateString();
            lbNumOfVacationDays.Text = "Number of vacation days:" +(monthCalendar1.SelectionRange.End-monthCalendar1.SelectionRange.Start);
        }
    }
}
