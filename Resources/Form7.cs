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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) ||
    string.IsNullOrEmpty(txtName.Text) ||
    string.IsNullOrEmpty(txtPhone.Text) ||
    string.IsNullOrEmpty(txtEmail.Text) ||
    string.IsNullOrEmpty(txtSalary.Text) ||
    comboGender.SelectedItem==null)
            {
                CheckTextEmptyFields(txtID);
                CheckTextEmptyFields(txtName);
                CheckTextEmptyFields(txtPhone);
                CheckTextEmptyFields(txtEmail);
                CheckTextEmptyFields(txtSalary);
                CheckTextEmptyFields(comboGender);
                return;
            }  
            ListViewItem item = new ListViewItem(txtID.Text);
            item.SubItems.Add(txtName.Text);
            if (comboGender.SelectedItem.ToString().ToLower()=="male")
            {
                item.ImageIndex = 0;
                item.SubItems.Add("Male");
            }
            else
            {
                item.ImageIndex = 1;
                item.SubItems.Add("Female");
            }
            item.SubItems.Add(txtPhone.Text);
            item.SubItems.Add(dateTimePicker1.Value.ToShortDateString());
            item.SubItems.Add(txtSalary.Text);
            item.SubItems.Add(txtEmail.Text);

            listView1.Items.Add(item);

            txtID.Clear();
            txtEmail.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtSalary.Clear();
            comboGender.SelectedItem = null;
            dateTimePicker1.Value= DateTime.Today;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(comboBox1.SelectedItem.ToString().ToLower())
            {
                case "large icon":
                    listView1.View = View.LargeIcon;
                    break;
                case "small icon":
                    listView1.View = View.SmallIcon;
                    break;
                case "list":
                    listView1.View = View.List;
                    break;
                case "tile":
                    listView1.View = View.Tile;
                    break;
                case "details":
                    listView1.View = View.Details;
                    break;
                default:
                    listView1.View = View.Details;
                    break;
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnDeletePerson_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
                listView1.SelectedItems[0].Remove();
        }
 
        void CheckTextEmptyFields(object sender)
        {
            Control txtBox = (Control)sender;
            
            if (string.IsNullOrWhiteSpace(txtBox.Text))
            {
                errorProvider1.SetError(txtBox, "this field is required!");
            }
            else
            {
                errorProvider1.SetError(txtBox, "");
            }
            
           
        }
        private void ErrorProvider(object sender, CancelEventArgs e)
        {
            CheckTextEmptyFields(sender);
        }

        private void comboGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboGender.SelectedIndex >= 0)
                errorProvider1.SetError(comboGender, "");
        }

        

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
