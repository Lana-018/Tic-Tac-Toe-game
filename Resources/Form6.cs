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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtID.Text)||
                string.IsNullOrEmpty(txtName.Text)||
                string.IsNullOrEmpty(txtEmail.Text)||
                string.IsNullOrEmpty(txtPhone.Text)||
                string.IsNullOrEmpty(txtSalary.Text)||
                !rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("Data is not completed!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ListViewItem item = new ListViewItem(txtID.Text.Trim());
            
            if(rbMale.Checked)
            item.ImageIndex = 0;
            else item.ImageIndex = 1;

            item.SubItems.Add(txtName.Text.Trim());
            item.SubItems.Add(txtPhone.Text.Trim());
            item.SubItems.Add(txtEmail.Text.Trim());
            item.SubItems.Add(txtSalary.Text.Trim());

            listView1.Items.Add(item);

            txtID.Clear();
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtSalary.Clear();
            
            txtID.Focus();
        }

        private void comboView_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboView.Text.ToLower())
            {
                case "details":
                listView1.View=View.Details;
                    break;
                case "small icon":
                    listView1.View = View.SmallIcon;
                    break;
                case "large icon":
                    listView1.View = View.LargeIcon;
                    break;
                case "tile":
                    listView1.View = View.Tile;
                    break;
                case "list":
                    listView1.View = View.List;
                    break;

                default:
                    listView1.View = View.Details;
                    break;
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
                listView1.SelectedItems[0].Remove();
        }
    }
}
