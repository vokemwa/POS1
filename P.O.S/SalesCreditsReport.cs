using CrystalDecisions.CrystalReports.Engine;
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
    public partial class SalesCreditsReport : Form
    {
        public SalesCreditsReport()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {

                ReportDocument report = new ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

                report.Load(Environment.CurrentDirectory + "\\Reports\\GeneralSalesCredits.rpt");
                report.FileName = Environment.CurrentDirectory + "\\Reports\\GeneralSalesCredits.rpt";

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
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
