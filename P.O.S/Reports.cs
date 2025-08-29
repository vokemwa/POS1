using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using System.Net.Mail;

namespace P.O.S
{
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
        }

        public void btnView_Click(object sender, EventArgs e)
        {

            try
            {
                if (rdlDetailed.Checked == true)
                {
                    PrintDetailed();

                }
                else if (rdsummary.Checked == true)
                {
                    PrintSummary();
                }

              
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }
        private void SendCompletedCallback(object sender, AsyncCompletedEventArgs e)
        {
            // Get the unique identifier for this asynchronous operation.
            String token = (string)e.UserState;

            if (e.Cancelled)
            {
                //  lststatus.Items.Add("Send canceled." + token);
            }
            if (e.Error != null)
            {
                // lststatus.Items.Add(token + e.Error.ToString());
            }
            else
            {

                //  lststatus.Items.Add(token);
            }
            
        }
       

        private void PrintSummary()
        {
            ReportDocument report = new ReportDocument();
            CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

            report.Load(Environment.CurrentDirectory + "\\Reports\\GeneralSales.rpt");
            report.FileName = Environment.CurrentDirectory + "\\Reports\\GeneralSales.rpt";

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

        private void PrintDetailed()
        {
            ReportDocument report = new ReportDocument();
            CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

            report.Load(Environment.CurrentDirectory + "\\Reports\\SalesPerUserBreakdown.rpt");
            report.FileName = Environment.CurrentDirectory + "\\Reports\\SalesPerUserBreakdown.rpt";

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

        private void rdlDetailed_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rdsummary_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
