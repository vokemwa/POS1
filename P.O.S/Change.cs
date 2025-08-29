using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P.O.S
{
    public partial class Change : Form
    {
        double Customersum = 0;
        public Change()
        {
            InitializeComponent();
        }

        private void Change_Load(object sender, EventArgs e)
        {
            txtTotals.Text = Program.sum.ToString();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTotals.Text))
            {
                MessageBox.Show("Tendered amount is required. Unable to pay");
                return;
            }
            if (string.IsNullOrEmpty(txtCustomerTotals.Text))
            {
                MessageBox.Show("Amount from the customer is required. Unable to pay");
                return;
            }
            if(Program.Unpaid==false)
            {
                if (Convert.ToDouble(txtTotals.Text) > Convert.ToDouble(txtCustomerTotals.Text))
                {
                    MessageBox.Show("Put the correct Amount from the customer. Unable to pay");
                    return;
                }
            }

            if (Program.Unpaid == true)
            {
                if (Convert.ToDouble(txtCustomerTotals.Text) >= Convert.ToDouble(txtTotals.Text))
                {
                    MessageBox.Show("I thought the customer has not paid fully. Kindly, look at Not paid status");
                    return;
                }

                
            }
            if (Program.Unpaid == true)
            {
                Program.TotalPaid = Convert.ToDecimal(txtCustomerTotals.Text);
                Program.totalsForUnpaid = Convert.ToDouble(txtTotals.Text);
            }

            else
            {
                Program.TotalPaid = Convert.ToDecimal(txtTotals.Text);
            }

            Program.txttotals = Convert.ToDouble(txtTotals.Text);
            Program.change = Convert.ToDouble(txtchange.Text);
            Program.CustomerTotals = Convert.ToDouble(txtCustomerTotals.Text);
            Customersum = Convert.ToDouble(txtCustomerTotals.Text);
            this.Close();
        }

        private void txtTotals_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double change = 0;
                
                    if (string.IsNullOrEmpty(txtTotals.Text))
                    {
                        MessageBox.Show("Amount Tendered can not be empty");
                        return;
                    }
               


                if (txtCustomerTotals.Text != "")
                {
                    change = Convert.ToDouble(txtCustomerTotals.Text) - Convert.ToDouble(txtTotals.Text);
                    if (change <= 0)
                    {
                        change = 0;
                    }
                }
                else
                {
                    change = 0;
                }

                txtchange.Text = Convert.ToString(change);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtCustomerTotals_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double change = 0;
                if (string.IsNullOrEmpty(txtTotals.Text))
                {
                    MessageBox.Show("Customer Amount can not be empty");
                    return;
                }

                if (txtCustomerTotals.Text != "")
                {
                    change = Convert.ToDouble(txtCustomerTotals.Text) - Convert.ToDouble(txtTotals.Text);
                    if (change <= 0)
                    {
                        change = 0;
                    }
                }
                else
                {
                    change = 0;
                }

                txtchange.Text = Convert.ToString(change);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
    }
}
