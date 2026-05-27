using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace SDT621_SUM_SECC_Q1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string mobile_code = txtCode.Text;
            string make = txtMake.Text;
            string quantity = txtQuantity.Text;

            if (string.IsNullOrEmpty(mobile_code))
            {
                MessageBox.Show("Please enter mobile code");
                return;
            }

            if (string.IsNullOrEmpty(make))
            {
                MessageBox.Show("Please enter a make");
                return;
            }

            if (string.IsNullOrEmpty(quantity))
            {
                MessageBox.Show("Please enter a quantity.");
                return;
            }
            lblOutput.Text = "Record Added";

            string full_phone = mobile_code + "-" + make + "-" + quantity;
            lstbox.Items.Add(full_phone);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (lstbox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a record for deletion");
                return;
            }

            lstbox.Items.RemoveAt(lstbox.SelectedIndex);

            MessageBox.Show("Record Deleted Successfully");
            lblOutput.Text = "Record Deleted";
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string searchText = txtCode.Text;

            if (searchText == "")
            {
                MessageBox.Show("Enter mobile code name to search");
                return;
            }

            foreach (string item in lstbox.Items)
            {
                if (item.ToLower().Contains(searchText.ToLower()))
                {
                    MessageBox.Show("Record Found:\n" + item);
                    return;
                }
            }
            MessageBox.Show("Record Not Found");
            lblOutput.Text = "Record Deleted";
        }
    }
}
           