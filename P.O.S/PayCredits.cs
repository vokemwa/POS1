using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P.O.S
{
    public partial class PayCredits : Form
    {
        public PayCredits()
        {
            InitializeComponent();
        }

        private void PayCredits_Load(object sender, EventArgs e)
        {

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadList();
        }

        private void LoadList()
        {
            try
            {
                listView1.Items.Clear();
                SqlCommand cmd = new SqlCommand("SELECT DISTINCT SalesNo,Customer,SoldBy,[dbo].[GETTOTALS] (SalesNo,'" + dtpFrom.Value + "','" + dtpTo.Value + "') AS TotalSold,TotalAmountPaid FROM sales WHERE DateSold BETWEEN '" + dtpFrom.Value + "' AND '" + dtpTo.Value + "' AND NotPaidStatus=1", Program.conn());
                cmd.CommandType = CommandType.Text;
                SqlDataReader rdr = null;
                rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {

                    ListViewItem lvi = new ListViewItem(rdr["SalesNo"].ToString());
                    lvi.SubItems.Add(rdr["Customer"].ToString());
                    lvi.SubItems.Add(rdr["SoldBy"].ToString());
                    lvi.SubItems.Add(rdr["TotalSold"].ToString());
                    lvi.SubItems.Add(rdr["TotalAmountPaid"].ToString());
                    listView1.Items.Add(lvi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void btnPay_Click(object sender, EventArgs e)
        {

             try
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    foreach (ListViewItem item in listView1.SelectedItems)
                    {
                        if(string.IsNullOrEmpty(txtPay.Text))
                        {
                            MessageBox.Show("Enter amount to pay");
                            return;
                        }
                        if (Convert.ToDecimal(txtPay.Text) > Convert.ToDecimal(item.SubItems[3].Text))
                        {
                            MessageBox.Show("The amount is greater than the total sale");
                            return;
                        }

                        decimal amounttopay = 0;
                        amounttopay = Convert.ToDecimal(item.SubItems[4].Text) + Convert.ToDecimal(txtPay.Text);
                        if (amounttopay>Convert.ToDecimal(item.SubItems[3].Text))
                        {
                            MessageBox.Show("The amount from customer should not be more than total sale. Put the correct amount");
                            return;
                        }
                        SqlCommand cmd2 = new SqlCommand("update sales SET TotalAmountPaid= '" + amounttopay + "' WHERE DateSold BETWEEN '" + dtpFrom.Value + "' AND '" + dtpTo.Value + "'  AND NotPaidStatus=1 AND SalesNo=  '" + item.SubItems[0].Text + "'", Program.conn());
                        cmd2.CommandType = CommandType.Text;
                        cmd2.ExecuteNonQuery();

                        decimal amount =0;
                        SqlCommand cmd1 = new SqlCommand("SELECT DISTINCT SalesNo, TotalAmountPaid FROM sales WHERE SalesNo='" + item.SubItems[0].Text + "' AND NotPaidStatus=1", Program.conn());
                        cmd1.CommandType = CommandType.Text;
                        SqlDataReader dr = cmd1.ExecuteReader();

                        while (dr.Read())
                        {
                            amount = Convert.ToDecimal(dr[1].ToString());
                        }
                         //LoadList();

                        if (Convert.ToDecimal(item.SubItems[3].Text) == amount)
                         {
                             SqlCommand cmd = new SqlCommand("update sales SET NotPaidStatus= 0 WHERE NotPaidStatus=1 AND SalesNo=  '" + item.SubItems[0].Text + "'", Program.conn());
                             cmd.CommandType = CommandType.Text;
                             cmd.ExecuteNonQuery();
                         }
                         LoadList();
                         txtPay.Text = "";
                    }
                }
                else
                {
                    MessageBox.Show("Ensure to select customer");
                    txtPay.Text = "";
                    return;
                }

                MessageBox.Show("Payment Made Successful");

            }


             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }

           
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SalesCreditsReport rpt = new SalesCreditsReport();
            rpt.Show();
        }
    }
}
