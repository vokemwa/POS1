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
   
    public partial class CompanyInfo : Form
    {
        string IDs = "0";
        public CompanyInfo()
        {
            InitializeComponent();
        }

        private void CompanyInfo_Load(object sender, EventArgs e)
        {
            LoadList();
        }

        private void clear()
        {
            try
            {
                IDs = "0";
                txtCompany.Text = "";
                txtEmail.Text = "";
                txtLocation.Text = "";
                txtPhone.Text = "";
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void LoadList()
        {
            try
            {
                listView1.Items.Clear();

                using (SqlConnection conn01 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ID, CompanyName,PhoneNo,Location,Email,IsActive from CompanyInfo", conn01);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader dr = null;
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(dr["ID"].ToString());
                        lvi.SubItems.Add(dr["CompanyName"].ToString());
                        lvi.SubItems.Add(dr["PhoneNo"].ToString());
                        lvi.SubItems.Add(dr["Location"].ToString());
                        lvi.SubItems.Add(dr["Email"].ToString());
                        lvi.SubItems.Add(dr["IsActive"].ToString());
                        listView1.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String ID1 = "";
            String IsActive1;
            try
            {
                if (string.IsNullOrEmpty(txtCompany.Text))
                {
                    MessageBox.Show("Company Name Required!", "Company", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                if (IDs == "0")
                { 

                    using (SqlConnection conn005 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("SELECT ID, IsActive from CompanyInfo where IsActive=1", conn005);
                        cmd.CommandType = CommandType.Text;
                        SqlDataReader rdr = null;
                        rdr = cmd.ExecuteReader();
                        if(rdr.HasRows)
                        {
                            while(rdr.Read())
                            {
                                ID1 = rdr[0].ToString();
                                IsActive1 = rdr[1].ToString();

                                if(chkIsActive.Checked== Convert.ToBoolean(IsActive1))
                                {
                                    MessageBox.Show("You can only have one company with status Active", "Company Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                                else
                                {
                                    using (SqlConnection conn02 = Program.conn())
                                    {
                                        SqlCommand cmd333 = new SqlCommand("Insert into CompanyInfo(CompanyName,PhoneNo,Location,Email,IsActive,DateDone,DoneBy) values( '" + txtCompany.Text.Replace("'", @"") + "','" + txtPhone.Text + "','" + txtLocation.Text + "','" + txtEmail.Text + "','" + chkIsActive.Checked + "','" + DateTime.Now.ToString("yyyy-MM-dd") + "','" + Program.username + "')", conn02);
                                        cmd333.CommandType = CommandType.Text;
                                        cmd333.ExecuteNonQuery();
                                    }
                                }
                                
                               
                            }
                        }                       
                        else
                        {
                            using (SqlConnection conn02 = Program.conn())
                            {
                                SqlCommand cmd333 = new SqlCommand("Insert into CompanyInfo(CompanyName,PhoneNo,Location,Email,IsActive,DateDone,DoneBy) values( '" + txtCompany.Text.Replace("'", @"") + "','" + txtPhone.Text + "','" + txtLocation.Text + "','" + txtEmail.Text + "','" + chkIsActive.Checked + "','" + DateTime.Now.ToString("yyyy-MM-dd") + "','" + Program.username + "')", conn02);
                                cmd333.CommandType = CommandType.Text;
                                cmd333.ExecuteNonQuery();
                            }
                        }
                    }
                   

                    LoadList();
                    clear();
                    IDs = "0";

                }
                else
                {
                    using (SqlConnection conn010 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("SELECT ID, IsActive from CompanyInfo where IsActive=1", conn010);
                        cmd.CommandType = CommandType.Text;
                        SqlDataReader rdr = null;
                        rdr = cmd.ExecuteReader();
                        if (rdr.HasRows)
                        {
                            while (rdr.Read())
                            {
                                ID1 = rdr[0].ToString();
                                IsActive1 = rdr[1].ToString();

                                if (chkIsActive.Checked == Convert.ToBoolean(IsActive1))
                                {
                                    if(IDs!=ID1)
                                    {
                                        MessageBox.Show("You can only have one company with status Active", "Company Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        return;
                                    }
                                    else
                                    {
                                        using (SqlConnection conn04 = Program.conn())
                                        {
                                            SqlCommand cmd111 = new SqlCommand("update CompanyInfo set CompanyName='" + txtCompany.Text.Replace("'", @"") + "', PhoneNo='" + txtPhone.Text + "', Location='" + txtLocation.Text + "',Email='" + txtEmail.Text + "', IsActive='" + chkIsActive.Checked + "', ModifiedBy='" + Program.username + "' where ID=" + IDs + "", conn04);
                                            cmd111.CommandType = CommandType.Text;
                                            cmd111.ExecuteNonQuery();
                                        }
                                    }
                                    
                                }
                                else
                                {
                                    using (SqlConnection conn04 = Program.conn())
                                    {
                                        SqlCommand cmd111 = new SqlCommand("update CompanyInfo set CompanyName='" + txtCompany.Text.Replace("'", @"") + "', PhoneNo='" + txtPhone.Text + "', Location='" + txtLocation.Text + "',Email='" + txtEmail.Text + "', IsActive='" + chkIsActive.Checked + "', ModifiedBy='" + Program.username + "' where ID=" + IDs + "", conn04);
                                        cmd111.CommandType = CommandType.Text;
                                        cmd111.ExecuteNonQuery();
                                    }
                                }


                            }
                        }
                        else
                        {
                            using (SqlConnection conn04 = Program.conn())
                            {
                                SqlCommand cmd111 = new SqlCommand("update CompanyInfo set CompanyName='" + txtCompany.Text.Replace("'", @"") + "', PhoneNo='" + txtPhone.Text + "', Location='" + txtLocation.Text + "',Email='" + txtEmail.Text + "', IsActive='" + chkIsActive.Checked + "', ModifiedBy='" + Program.username + "' where ID=" + IDs + "", conn04);
                                cmd111.CommandType = CommandType.Text;
                                cmd111.ExecuteNonQuery();
                            }
                        }

                    }

                    


                    LoadList();
                    clear();
                    IDs = "0";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void listView1_Click(object sender, EventArgs e)
        {
            Boolean fff;
            try
            {
                if (listView1.Items.Count > 0)
                {
                    IDs = listView1.SelectedItems[0].SubItems[0].Text;
                    txtCompany.Text = listView1.SelectedItems[0].SubItems[1].Text;
                    txtPhone.Text = listView1.SelectedItems[0].SubItems[2].Text;
                    txtLocation.Text = listView1.SelectedItems[0].SubItems[3].Text;
                    txtEmail.Text = listView1.SelectedItems[0].SubItems[4].Text;                   
                    fff = Convert.ToBoolean(listView1.SelectedItems[0].SubItems[5].Text);
                    chkIsActive.Checked = fff;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
