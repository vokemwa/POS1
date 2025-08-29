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
    public partial class ExpensesReport : Form
    {
        public ExpensesReport()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ReportDocument report = new ReportDocument();
            CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

            report.Load(Environment.CurrentDirectory + "\\Reports\\ExpensesReport.rpt");
            report.FileName = Environment.CurrentDirectory + "\\Reports\\ExpensesReport.rpt";

            ConInfo.ConnectionInfo.UserID = Properties.Settings.Default.UserName;
            ConInfo.ConnectionInfo.Password = Properties.Settings.Default.Password;
            ConInfo.ConnectionInfo.ServerName = Properties.Settings.Default.Server;
            ConInfo.ConnectionInfo.DatabaseName = Properties.Settings.Default.Db;



            report.Database.Tables[0].ApplyLogOnInfo(ConInfo);

            report.SetParameterValue("@From", dtDateFrom.Value.ToString("yyyy-MM-dd"));
            report.SetParameterValue("@To", dtDateTo.Value.ToString("yyyy-MM-dd"));


            //MailMessage mail = new MailMessage();
            //SmtpClient SmtpServer = new SmtpClient(Properties.Settings.Default.SMTPServer);
            //mail.From = new MailAddress("vinorex23@gmail.com", "Sales Report");
            //mail.To.Add("vinorex23@gmail.com");
            //mail.Subject = "Test";
            //mail.Body = "Testing";
            //mail.IsBodyHtml = true;
            //SmtpServer.Port = Convert.ToInt32(Properties.Settings.Default.SMTPPort);
            //SmtpServer.Credentials = new System.Net.NetworkCredential(Properties.Settings.Default.SMTPUsername, Properties.Settings.Default.SMTPPassword);
            //SmtpServer.EnableSsl = true;


            //SmtpServer.SendCompleted += new
            //SendCompletedEventHandler(SendCompletedCallback);
            //string userState = "vinorex23@gmail.com" + " Sent successfully";
            //SmtpServer.SendAsync(mail, userState);

            frmViewer frm = new frmViewer();
            frm.crystalReportViewer1.ReportSource = report;
            frm.crystalReportViewer1.Refresh();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
