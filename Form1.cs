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

namespace Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLTR_Click(object sender, EventArgs e)
        {
            txtMainText.RightToLeft= RightToLeft.No;
        }

        private void btnRTL_Click(object sender, EventArgs e)
        {
            txtMainText.RightToLeft = RightToLeft.Yes;
        }

        private void btnCenter_Click(object sender, EventArgs e)
        {
            txtMainText.TextAlign=HorizontalAlignment.Center;
        }

        private void btnAlignLeft_Click(object sender, EventArgs e)
        {
           txtMainText.TextAlign = HorizontalAlignment.Left;
        }

        private void btnAlignRight_Click(object sender, EventArgs e)
        {
            txtMainText.TextAlign = HorizontalAlignment.Right;
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            txtMainText.Font = new Font(txtMainText.Font,FontStyle.Bold);
        }

        private void btnUnderlined_Click(object sender, EventArgs e)
        {
            txtMainText.Font = new Font(txtMainText.Font, FontStyle.Underline);
        }

        private void btnItalicText_Click(object sender, EventArgs e)
        {
            txtMainText.Font = new Font(txtMainText.Font, FontStyle.Italic);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnChangeTextColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                txtMainText.ForeColor = colorDialog1.Color;
            }
        }

        private void btnChangePageColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                txtMainText.BackColor = colorDialog1.Color;
            }
        }

        private void numericUpDown_ForeSize_ValueChanged(object sender, EventArgs e)
        {
            txtMainText.Font =new Font(txtMainText.Font.FontFamily,(byte) numericUpDown_ForeSize.Value);
        }

        private void btnFontSettings_Click(object sender, EventArgs e)
        {
            if(fontDialog1.ShowDialog()==DialogResult.OK)
            {
                txtMainText.Font = fontDialog1.Font;
                txtMainText.ForeColor = fontDialog1.Color;
            }
        }

        private void fontDialog1_Apply(object sender, EventArgs e)
        {
            txtMainText.Font=fontDialog1.Font;
            txtMainText.ForeColor=fontDialog1.Color;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            saveFileDialog1.InitialDirectory = "@/C:";
            saveFileDialog1.Title = "Save";
            saveFileDialog1.Filter = "Text Files(*.txt)|*.txt|PDF Files (*.pdf)|*.pdf";
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.FilterIndex = 1;

            if(saveFileDialog1.ShowDialog()==DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog1.FileName, txtMainText.Text);
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = "@/C:";
            openFileDialog1.Filter = "Text Files(*.txt)|*.txt|Word Files(*.dox)|*.dox";
            openFileDialog1.Multiselect = true;
            if (openFileDialog1.ShowDialog()==DialogResult.OK)
            {
                foreach (string file in openFileDialog1.FileNames)
                {
                    MessageBox.Show(file);
                }
            }
        }

        private void btnFolderBrowzing_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowNewFolderButton = true;
            if(folderBrowserDialog1.ShowDialog()==DialogResult.OK)
            {
                MessageBox.Show(folderBrowserDialog1.SelectedPath);
            }
        }
    }
}
