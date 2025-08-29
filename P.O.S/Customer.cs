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
    public partial class Customer : Form
    {
        string ID = "0";
        public Customer()
        {
            InitializeComponent();
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            LoadList();
        }
        private void LoadList()
        {
            try
            {
                lstCustomer.Items.Clear();

                using (SqlConnection conn01 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ID, FullNames from Customers", conn01);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader dr = null;
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(dr["ID"].ToString());
                        lvi.SubItems.Add(dr["FullNames"].ToString());                        
                        lstCustomer.Items.Add(lvi);
                    }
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

        private void listView1_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstCustomer.Items.Count > 0)
                {
                    ID = lstCustomer.SelectedItems[0].SubItems[0].Text;
                    txtCustomer.Text = lstCustomer.SelectedItems[0].SubItems[1].Text;                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtCustomer.Text))
                {
                    MessageBox.Show("Full Names Required!", "Full Names", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (ID == "0")
                {
                    using (SqlConnection conn02 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("Insert into Customers(FullNames,DoneBy,DateDone,ModifiedBy) values( '" + txtCustomer.Text.Replace("'", @"") + "', '" + Program.username + "','" + DateTime.Now.ToString("yyyy-MM-dd") + "','" + Program.username + "')", conn02);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }

                    LoadList();
                    clear();
                    ID = "0";

                }
                else
                {
                                  
                    using (SqlConnection conn04 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("update customers set Fullnames='" + txtCustomer.Text.Replace("'", @"") + "',ModifiedBy='" + Program.username + "' where ID=" + ID + "", conn04);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }                  

                    LoadList();
                    clear();
                    ID = "0";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void clear()
        {
            try
            {
                ID = "0";
                txtCustomer.Text = "";               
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

        private void btnclear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void txtCustomer_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
