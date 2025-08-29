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
    public partial class Users : Form
    {
        string ID = "0";
        DateTime TodayDate = DateTime.Now;
        public Users()
        {
            InitializeComponent();
        }

        public void btnSave_Click(object sender, EventArgs e)
        {
            string FullNames = "";
            string UserName = "";
            string Password = "";
            string Category = "";
            string doneby = "";
            string Status = "";
            try
            {
                if (string.IsNullOrEmpty(txtFullNames.Text))
                {
                    MessageBox.Show("Full Names Required");
                    return;
                }

                if (string.IsNullOrEmpty(txtPassword.Text))
                {
                    MessageBox.Show("Password Required");
                    return;
                }
                if (string.IsNullOrEmpty(txtUserHName.Text))
                {
                    MessageBox.Show("UserName Required");
                    return;

                }

                if (string.IsNullOrEmpty(cboCategory.Text))
                {
                    MessageBox.Show("Category Required");
                    return;
                }


                if (ID == "0")
                {
                    using (SqlConnection conn01 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("Insert into Users(UserName,Password,FullNames,Category,DoneBy,ModifiedBy,DateDone,IsActive) values( '" + txtUserHName.Text.Replace("'", @"") + "','" + txtPassword.Text + "','" + txtFullNames.Text.Replace("'", @"") + "', '" + cboCategory.Text + "', '" + Program.username + "','" + Program.username + "', '" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "', '" + checkBox1.Checked + "')", conn01);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User was Saved successfully", "Users", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //return;
                    }
                        
                    LoadList();
                    Clear();
                    ID = "0";
                }
                else
                {
                    using (SqlConnection conn02 = Program.conn())
                    {
                        SqlCommand cmd10 = new SqlCommand("select username,Password,FullNames,Category,DoneBy,IsActive from users where ID = " + ID + "", conn02);
                        cmd10.CommandType = CommandType.Text;
                        SqlDataReader dr10 = cmd10.ExecuteReader();
                        while (dr10.Read())
                        {
                            UserName = dr10[0].ToString();
                            Password = dr10[1].ToString();
                            FullNames = dr10[2].ToString();
                            Category = dr10[3].ToString();
                            doneby = dr10[4].ToString();
                            Status = dr10[5].ToString();
                        }
                    }

                    using (SqlConnection conn03 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("update users set UserName='" + txtUserHName.Text.Replace("'", @"") + "',Password='" + txtPassword.Text + "',FullNames='" + txtFullNames.Text.Replace("'", @"") + "',Category='" + cboCategory.Text + "',ModifiedBy='" + Program.username + "', DateDone='" + TodayDate.ToString("yyyy/MM/dd HH:mm:ss") + "', IsActive='" + checkBox1.Checked + "' where ID=" + ID + "", conn03);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User was Updated successfully", "Users", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                       

                    string descr = "";

                    using (SqlConnection conn04 = Program.conn())
                    {
                        descr = "User Changes: Changed From: UserName- " + UserName + ", Password- " + Password + ", FullNames- " + FullNames + ", Category- " + Category + ", doneby- " + doneby + ",Status- " + Status + ": ChangedTo: UserName- " + txtUserHName.Text + ", FullNames- " + txtFullNames.Text + ", Category- " + cboCategory.Text + ", DoneBy- " + Program.username + ",Status- " + checkBox1.Text + "";
                        SqlCommand cmd11 = new SqlCommand("Insert into ActivityLog(Description,DateDone,DoneBy) values('" + descr + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "', '" + Program.username + "')", conn04);
                        cmd11.CommandType = CommandType.Text;
                        cmd11.ExecuteNonQuery();
                    }                     


                    LoadList();
                    Clear();
                    ID = "0";

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           

            
        }

        private void Clear()
        {
            try
            {
                txtUserHName.Text = "";
                txtPassword.Text = "";
                txtFullNames.Text = "";
                cboCategory.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
            
        }

        private void Users_Load(object sender, EventArgs e)
        {
            checkBox1.Checked = true;
            LoadList();
        }

        public void LoadList()
        {
            try
            {
                lstUsers.Items.Clear();

                using (SqlConnection conn05 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("Select * from Users", conn05);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["UserName"].ToString());
                        lvi.SubItems.Add(rdr["FullNames"].ToString());
                        lvi.SubItems.Add(rdr["Password"].ToString());
                        lvi.SubItems.Add(rdr["Category"].ToString());
                        lvi.SubItems.Add(rdr["IsActive"].ToString());
                        lstUsers.Items.Add(lvi);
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
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void lstUsers_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstUsers.Items.Count > 0)
                {
                    ID = lstUsers.SelectedItems[0].SubItems[0].Text;
                    txtUserHName.Text = lstUsers.SelectedItems[0].SubItems[1].Text;
                    txtFullNames.Text = lstUsers.SelectedItems[0].SubItems[2].Text;
                    txtPassword.Text = lstUsers.SelectedItems[0].SubItems[3].Text;
                    cboCategory.Text = lstUsers.SelectedItems[0].SubItems[4].Text;
                    checkBox1.Checked = Convert.ToBoolean(lstUsers.SelectedItems[0].SubItems[5].Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }

        private void lstUsers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
