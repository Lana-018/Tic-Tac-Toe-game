using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
           // if (maskedTextBox1.MaskCompleted)
            //    MessageBox.Show("True");
            //else MessageBox.Show("False");
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    comboBox1.Items.Add(comboBox1.Text);
        //}

        //private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    switch(comboBox1.SelectedItem.ToString().ToLower()) 
        //    {
        //        case "youtube":
        //            pictureBox1.Image = Image.FromFile(@"C:\Users\abdma\Downloads\youtube.png");
        //            label1.Text = "Youtube";
        //            linkLabel1.Text = "Youtube";
        //            break;
        //        case "programmingadvices":
        //            pictureBox1.Image = Image.FromFile(@"C:\\Users\\abdma\\Downloads\programmingAdvices.jpg");
        //            label1.Text = "Programming advices";
        //            linkLabel1.Text = "Programming advices";
        //            break;
        //        case "chatgpt":
        //            pictureBox1.Image = Image.FromFile(@"C:\\Users\\abdma\\Downloads\gpt.png");
        //            label1.Text = "Chat GPT";
        //            linkLabel1.Text = "Chat GPT";
        //            break;

        //    }
            
        //}

        private void Form3_Load(object sender, EventArgs e)
        {
        }

        //private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        //{
        //    switch(comboBox1.SelectedItem.ToString().ToLower())
        //    {
        //        case "youtube":
        //            linkLabel1.LinkVisited = true;
        //            System.Diagnostics.Process.Start("https://www.youtube.com/watch?v=kZayRUtiJ0E&list=RDeY5fgknba3M&index=3");
        //            break;
        //        case "programmingadvices":
        //            System.Diagnostics.Process.Start("https://programmingadvices.com/courses/2012538/lectures/45852686");
        //            break;
        //        case "chatgpt":
        //            System.Diagnostics.Process.Start("https://chatgpt.com");
        //            break;
        //    }
        //}

        //private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        //{
        //    switch (comboBox1.SelectedItem.ToString().ToLower())
        //    {
        //        case "youtube":
        //            linkLabel1.LinkVisited = true;
        //            System.Diagnostics.Process.Start("https://www.youtube.com/watch?v=kZayRUtiJ0E&list=RDeY5fgknba3M&index=3");
        //            break;
        //        case "programmingadvices":
        //            System.Diagnostics.Process.Start("https://programmingadvices.com/courses/2012538/lectures/45852686");
        //            break;
        //        case "chatgpt":
        //            System.Diagnostics.Process.Start("https://chatgpt.com");
        //            break;
        //    }
        //}

        private void button1_Click_1(object sender, EventArgs e)
        {
            checkedListBox1.Items.Add(textBox1.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            for(byte i=0;i<checkedListBox1.Items.Count;i++)
            {
                checkedListBox1.SetItemChecked(i, true); 
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            for (byte i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                MessageBox.Show(checkedListBox1.CheckedItems[i].ToString());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (byte i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.Remove( checkedListBox1.SelectedItem);
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label2.Text = checkedListBox1.CheckedItems.Count.ToString();
            label3.Text = (checkedListBox1.Items.Count - checkedListBox1.CheckedItems.Count).ToString();
           
        }
    }
}
