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
    public partial class frmActivityLogs : Form
    {
        public frmActivityLogs()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

                report.Load(Environment.CurrentDirectory + "\\Reports\\ActivityLog.rpt");
                report.FileName = Environment.CurrentDirectory + "\\Reports\\ActivityLog.rpt";

                ConInfo.ConnectionInfo.UserID = Properties.Settings.Default.UserName;
                ConInfo.ConnectionInfo.Password = Properties.Settings.Default.Password;
                ConInfo.ConnectionInfo.ServerName = Properties.Settings.Default.Server;
                ConInfo.ConnectionInfo.DatabaseName = Properties.Settings.Default.Db;



                report.Database.Tables[0].ApplyLogOnInfo(ConInfo);

                report.SetParameterValue("@From", dtDateFrom.Value.ToString("yyyy-MM-dd"));
                report.SetParameterValue("@To", dtDateTo.Value.ToString("yyyy-MM-dd"));

                frmViewer frm = new frmViewer();
                frm.crystalReportViewer1.ReportSource = report;
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btbclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmActivityLogs_Load(object sender, EventArgs e)
        {
            LoadList();
        }

        private void LoadList()
        {
            try
            {
                listView1.Items.Clear();
                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ID,Description, DoneBy, DateDone from ActivityLog", conn02);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["Description"].ToString());
                        lvi.SubItems.Add(rdr["DoneBy"].ToString());
                        lvi.SubItems.Add(rdr["DateDone"].ToString());
                        listView1.Items.Add(lvi);
                    }




                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            textBox1.Text = "";
            loadlistwithtxt();
        }
        private void loadlistwithtxt()
        {
            try
            {
                listView1.Items.Clear();
                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ID,Description, DoneBy, DateDone from ActivityLog where " +
                                                    "dbo.ActivityLog.Description LIKE '%" + txtsearch.Text + "%'", conn02);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["Description"].ToString());
                        lvi.SubItems.Add(rdr["DoneBy"].ToString());
                        lvi.SubItems.Add(rdr["DateDone"].ToString());
                        listView1.Items.Add(lvi);
                    }

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnlist_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            LoadListSearch();
        }

        private void LoadListSearch()
        {
            
            
            try
            {
                
                listView1.Items.Clear();

                using (SqlConnection conn08 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ID,Description, DoneBy, DateDone from ActivityLog where " +
                    "(dbo.ActivityLog.DateDone BETWEEN '" + dtDateFrom.Value.ToString("yyyy/MM/dd") + "' AND '" + dtDateTo.Value.ToString("yyyy/MM/dd") + "')", conn08);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["Description"].ToString());
                        lvi.SubItems.Add(rdr["DoneBy"].ToString());
                        lvi.SubItems.Add(rdr["DateDone"].ToString());
                        listView1.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void listView1_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.Items.Count > 0)
                {
                    textBox1.Text = listView1.SelectedItems[0].SubItems[1].Text;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            LoadList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ReportDocument report = new ReportDocument();
            CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

            report.Load(Environment.CurrentDirectory + "\\Reports\\ActivityLog.rpt");
            report.FileName = Environment.CurrentDirectory + "\\Reports\\ActivityLog.rpt";

            ConInfo.ConnectionInfo.UserID = Properties.Settings.Default.UserName;
            ConInfo.ConnectionInfo.Password = Properties.Settings.Default.Password;
            ConInfo.ConnectionInfo.ServerName = Properties.Settings.Default.Server;
            ConInfo.ConnectionInfo.DatabaseName = Properties.Settings.Default.Db;



            report.Database.Tables[0].ApplyLogOnInfo(ConInfo);

            report.SetParameterValue("@From", dtDateFrom.Value.ToString("yyyy-MM-dd"));
            report.SetParameterValue("@To", dtDateTo.Value.ToString("yyyy-MM-dd"));

            frmViewer frm = new frmViewer();
            frm.crystalReportViewer1.ReportSource = report;
            frm.crystalReportViewer1.Refresh();
            frm.ShowDialog();
        }
    }
}
