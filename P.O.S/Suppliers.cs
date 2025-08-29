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
    public partial class Suppliers : Form
    {
        string ID = "0";
        public Suppliers()
        {
            InitializeComponent();
        }

        private void Suppliers_Load(object sender, EventArgs e)
        {
            checkBox1.Checked = true;
            LoadList();
        }

        private void LoadList()
        {
            try
            {
                lstSupplies.Items.Clear();

                using (SqlConnection conn01 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ID,FullNames,Address,TelNo,IsActive FROM Suppliers", conn01);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["FullNames"].ToString());
                        lvi.SubItems.Add(rdr["Address"].ToString());
                        lvi.SubItems.Add(rdr["TelNo"].ToString());
                        lvi.SubItems.Add(rdr["IsActive"].ToString());
                        lstSupplies.Items.Add(lvi);
                    }
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }
        private void clear()
        {
            ID = "0";
            txtFullNames.Text = "";
            txtAddress.Text = "";
            txtTelNo.Text = "";
        }

        private void lstSupplies_Click(object sender, EventArgs e)
        {
            Boolean fff;
            try
            {
                if (lstSupplies.Items.Count > 0)
                {
                    ID = lstSupplies.SelectedItems[0].SubItems[0].Text;
                    txtFullNames.Text = lstSupplies.SelectedItems[0].SubItems[1].Text;
                    txtAddress.Text = lstSupplies.SelectedItems[0].SubItems[2].Text;
                    txtTelNo.Text = lstSupplies.SelectedItems[0].SubItems[3].Text;
                    fff = Convert.ToBoolean(lstSupplies.SelectedItems[0].SubItems[4].Text);
                    checkBox1.Checked = fff;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            frmPurchases frm = new frmPurchases();
            frm.refreshCombo();            
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtFullNames.Text))
                {
                    MessageBox.Show("Select FullNames");
                    return;
                }

                if (ID == "0")
                {
                    using (SqlConnection conn02 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("Insert into Suppliers(FullNames,Address,TelNo,DoneBy,ModifiedBy,DateDone,IsActive) values( '" + txtFullNames.Text.Replace("'", @"") + "', '" + txtAddress.Text.Replace("'", @"") + "','" + txtTelNo.Text + "', '" + Program.username + "','" + Program.username + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "', '" + checkBox1.Checked + "')", conn02);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                       
                    LoadList();
                    clear();
                    ID = "0";
                }
                else
                {
                    using (SqlConnection conn03 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("update Suppliers set FullNames='" + txtFullNames.Text.Replace("'", @"") + "', Address='" + txtAddress.Text.Replace("'", @"") + "',TelNo='" + txtTelNo.Text + "', ModifiedBy='" + Program.username + "', DateDone='" + DateTime.Now.ToString("yyyy/MM/dd") + "', IsActive= '" + checkBox1.Checked + "' where ID=" + ID + "", conn03);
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
    }
}
