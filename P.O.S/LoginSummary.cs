using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;


namespace P.O.S
{
    public partial class LoginSummary : Form
    {
        public LoginSummary()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnView_Click(object sender, EventArgs e)
        {        

            ReportDocument report = new ReportDocument();
            CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

            report.Load(Environment.CurrentDirectory + "\\Reports\\LoginSummaryReport.rpt");
            report.FileName = Environment.CurrentDirectory + "\\Reports\\LoginSummaryReport.rpt";

            ConInfo.ConnectionInfo.UserID = Properties.Settings.Default.UserName;
            ConInfo.ConnectionInfo.Password = Properties.Settings.Default.Password;
            ConInfo.ConnectionInfo.ServerName = Properties.Settings.Default.Server;
            ConInfo.ConnectionInfo.DatabaseName = Properties.Settings.Default.Db;



            report.Database.Tables[0].ApplyLogOnInfo(ConInfo);

            report.SetParameterValue("@PeriodFrom", dtDateFrom.Value.ToString("yyyy-MM-dd"));
            report.SetParameterValue("@PeriodTo", dtDateTo.Value.ToString("yyyy-MM-dd"));           

            frmViewer frm = new frmViewer();
            frm.crystalReportViewer1.ReportSource = report;
            frm.crystalReportViewer1.Refresh();
            frm.ShowDialog();
        }
    }
}
