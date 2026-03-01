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
    public partial class ParentForm : Form
    {
        public ParentForm()
        {
            InitializeComponent();
        }
        Form frm1 = new Form1();

        private void button1_Click(object sender, EventArgs e)
        {
            if(frm1.IsDisposed)
                frm1 = new Form1();
           // frm1.MdiParent = this;
            frm1.Show();

        }
        Form frm2 = new Form2();
        private void button2_Click(object sender, EventArgs e)
        {
            if(frm2.IsDisposed)
                frm2 = new Form2(); 
            frm2.MdiParent = this;
            frm2.Show();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            treeView1.Visible=true;
        }

        private void findNewClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("find");
        }
        Form ComplaintsForm = new Form1();
        private void complaintsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(ComplaintsForm.IsDisposed)
                ComplaintsForm = new Form1();
            ComplaintsForm.Show();
        }
    }
}
