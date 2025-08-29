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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
           try
            {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                MessageBox.Show("Username required");
                return;
            }


            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Password required");
                return;
            }
                using (SqlConnection conn05 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("select UserName,Password,FullNames,Category from Users where UserName='" + txtUserName.Text + "' and Password='" + txtPassword.Text + "' and IsActive=1", conn05);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            Program.Category = rdr["Category"].ToString();
                            Program.userFullNames = rdr["FullNames"].ToString();
                            Program.username = txtUserName.Text;
                        }
                        this.Hide();

                        frmMain frm = new frmMain();
                        using (SqlConnection conn02 = Program.conn())
                        {
                            SqlCommand cmd5 = new SqlCommand("[TimeLogins]", conn02);
                            cmd5.CommandType = CommandType.StoredProcedure;
                            cmd5.Parameters.AddWithValue("@UserName", txtUserName.Text);
                            cmd5.Parameters.AddWithValue("@ActivityDate", DateTime.UtcNow);
                            cmd5.Parameters.AddWithValue("@Timings", DateTime.Now.ToString("hh:mm tt"));
                            cmd5.Parameters.AddWithValue("@Descriptions", "Time Logged In");
                            cmd5.ExecuteNonQuery();
                        }

                        frm.ShowDialog();
                        //using (SqlConnection conn04 = Program.conn())
                        //{
                        //    SqlCommand cmd4 = new SqlCommand("[InventoryLimits]", conn04);
                        //    cmd4.CommandType = CommandType.StoredProcedure;
                        //    SqlDataReader rdr4 = null;
                        //    rdr4 = cmd4.ExecuteReader();
                        //    if (rdr4.HasRows)
                        //    {
                        //        InventoryLimits frm4 = new InventoryLimits();
                        //        using (SqlConnection conn01 = Program.conn())
                        //        {
                        //            SqlCommand cmd6 = new SqlCommand("[TimeLogins]", conn01);
                        //            cmd6.CommandType = CommandType.StoredProcedure;
                        //            cmd6.Parameters.AddWithValue("@UserName", txtUserName.Text);
                        //            cmd6.Parameters.AddWithValue("@ActivityDate", DateTime.UtcNow);
                        //            cmd6.Parameters.AddWithValue("@Timings", DateTime.Now.ToString("hh:mm tt"));
                        //            cmd6.Parameters.AddWithValue("@Descriptions", "Time Logged In");
                        //            cmd6.ExecuteNonQuery();
                        //        }

                        //        frm4.ShowDialog();
                        //    }
                        //    else
                        //    {
                        //        frmMain frm = new frmMain();
                        //        using (SqlConnection conn02 = Program.conn())
                        //        {
                        //            SqlCommand cmd5 = new SqlCommand("[TimeLogins]", conn02);
                        //            cmd5.CommandType = CommandType.StoredProcedure;
                        //            cmd5.Parameters.AddWithValue("@UserName", txtUserName.Text);
                        //            cmd5.Parameters.AddWithValue("@ActivityDate", DateTime.UtcNow);
                        //            cmd5.Parameters.AddWithValue("@Timings", DateTime.Now.ToString("hh:mm tt"));
                        //            cmd5.Parameters.AddWithValue("@Descriptions", "Time Logged In");
                        //            cmd5.ExecuteNonQuery();
                        //        }

                        //        frm.ShowDialog();

                        //    }
                        //}



                    }
                    else
                    {
                        MessageBox.Show("Wrong Password or Username or UserName has been Disabled. Contact Administrator for Help", "Login Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                   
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

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
