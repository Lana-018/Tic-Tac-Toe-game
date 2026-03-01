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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void btnStartTimer_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void btnStopTimer_Click(object sender, EventArgs e)
        {
            timer1.Enabled=false;
        }
        void ShowColorChangedNotification()
        {
            notifyIcon1.Icon = SystemIcons.Application;
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.BalloonTipText = "Color is changed :-)";
            notifyIcon1.BalloonTipTitle = "Watch form 5 window!";
            notifyIcon1.ShowBalloonTip(10000);
        }
        int count = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            count++;
            if (count % 10 == 0)
            {
                this.BackColor = Color.FromArgb(255 - count, 0, count + 100);
                ShowColorChangedNotification();
            }
                if (count == 155)
                count = 0;
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            MessageBox.Show(treeView1.SelectedNode.Text);
        }
        void CheckNodes(TreeNode Node, bool IsChecked)
        {
            foreach (TreeNode n in Node.Nodes)
            {
                n.Checked= IsChecked;
                if (n.Nodes.Count > 0)
                    CheckNodes(n,IsChecked);
            }
        }
        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {
            CheckNodes(e.Node, e.Node.Checked);
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            timer2.Enabled = true;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;

            string message;
            for (byte i = 0; i <5; i++)
            {
                progressBar1.Value += 20;
                message = (((float)(progressBar1.Value / progressBar1.Maximum) * 100) + "%").ToString();
                label1.Text = message;
            }
            timer2.Enabled=false;
        }
    }
}
