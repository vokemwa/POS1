using CrystalDecisions.CrystalReports.Engine;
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
    public partial class PrintReceipts : Form
    {
        public PrintReceipts()
        {
            InitializeComponent();
        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            loadlistwithtxt1();
        }
        private void loadlistwithtxt1()
        {
            DateTime fff;
            try
            {
                listView1.Items.Clear();

                using (SqlConnection conn06 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand(
                     "select distinct SalesNo, TotalAmountPaid, change, DateSold, Customer,CustomerTotals FROM [POS].[dbo].[Sales]" +
                    "WHERE (SalesNo LIKE '%" + txtsearch.Text + "%') or (TotalAmountPaid LIKE '%" + txtsearch.Text + "%') or (Customer LIKE '%" + txtsearch.Text + "%') order by SalesNo desc"
                    , conn06);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(rdr["SalesNo"].ToString());
                        lvi.SubItems.Add(rdr["TotalAmountPaid"].ToString());
                        lvi.SubItems.Add(rdr["change"].ToString());
                        lvi.SubItems.Add(rdr["DateSold"].ToString());
                        lvi.SubItems.Add(rdr["Customer"].ToString());
                        lvi.SubItems.Add(rdr["CustomerTotals"].ToString());
                        listView1.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void PrintReceipts_Load(object sender, EventArgs e)
        {
            LoadList1();
        }

        private void LoadList1()
        {
            DateTime fff;
            try
            {
                listView1.Items.Clear();

                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("select distinct SalesNo, TotalAmountPaid, change, DateSold, Customer, CustomerTotals FROM [POS].[dbo].[Sales] order by DateSold desc", conn02);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["SalesNo"].ToString());
                        lvi.SubItems.Add(rdr["TotalAmountPaid"].ToString());
                        lvi.SubItems.Add(rdr["change"].ToString());
                        lvi.SubItems.Add(rdr["DateSold"].ToString());
                        lvi.SubItems.Add(rdr["Customer"].ToString());
                        lvi.SubItems.Add(rdr["CustomerTotals"].ToString());
                        listView1.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void dtDateFrom_ValueChanged(object sender, EventArgs e)
        {
           
            try
            {
                listView1.Items.Clear();

                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("select distinct SalesNo, TotalAmountPaid, change, DateSold, Customer,CustomerTotals FROM [POS].[dbo].[Sales] where datesold between '" + dtDateFrom.Value.ToString("yyyy-MM-dd") + "' and '" + dtDateTo.Value.ToString("yyyy-MM-dd") + "' order by SalesNo desc", conn02);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["SalesNo"].ToString());
                        lvi.SubItems.Add(rdr["TotalAmountPaid"].ToString());
                        lvi.SubItems.Add(rdr["change"].ToString());
                        lvi.SubItems.Add(rdr["DateSold"].ToString());
                        lvi.SubItems.Add(rdr["Customer"].ToString());
                        lvi.SubItems.Add(rdr["CustomerTotals"].ToString());
                        listView1.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dtDateTo_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                listView1.Items.Clear();

                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("select distinct SalesNo, TotalAmountPaid, change, DateSold, Customer,CustomerTotals FROM [POS].[dbo].[Sales] where datesold between '" + dtDateFrom.Value.ToString("yyyy-MM-dd") + "' and '" + dtDateTo.Value.ToString("yyyy-MM-dd") + "' order by SalesNo desc", conn02);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["SalesNo"].ToString());
                        lvi.SubItems.Add(rdr["TotalAmountPaid"].ToString());
                        lvi.SubItems.Add(rdr["change"].ToString());
                        lvi.SubItems.Add(rdr["DateSold"].ToString());
                        lvi.SubItems.Add(rdr["Customer"].ToString());
                        lvi.SubItems.Add(rdr["CustomerTotals"].ToString());
                        listView1.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ReportDocument report = new ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

                report.Load(Environment.CurrentDirectory + "\\Reports\\CashSaleReceipt.rpt");
                report.FileName = Environment.CurrentDirectory + "\\Reports\\CashSaleReceipt.rpt";

                ConInfo.ConnectionInfo.UserID = Properties.Settings.Default.UserName;
                ConInfo.ConnectionInfo.Password = Properties.Settings.Default.Password;
                ConInfo.ConnectionInfo.ServerName = Properties.Settings.Default.Server;
                ConInfo.ConnectionInfo.DatabaseName = Properties.Settings.Default.Db;



                report.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                //report.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;


                report.SetParameterValue("@ReceiptNo", listView1.SelectedItems[0].SubItems[0].Text);
                report.SetParameterValue("@Change", Convert.ToDecimal(listView1.SelectedItems[0].SubItems[2].Text));
                report.SetParameterValue("@CustomerTotals", Convert.ToDecimal(listView1.SelectedItems[0].SubItems[5].Text));
                report.SetParameterValue("@UnpaidT", Convert.ToDecimal(0));

                frmViewer frm = new frmViewer();
                frm.crystalReportViewer1.ReportSource = report;
                frm.crystalReportViewer1.Refresh();
                frm.ShowDialog();

            }
            else
            {
                MessageBox.Show("Kindly select the item to view the details");
                return;
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
