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
   
    public partial class inventoryLimts : Form
    {
        string ID = "0";
        public inventoryLimts()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLevels.Text))
            {
                MessageBox.Show("Set Inventory Limits", "Limits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ID == "0")
            {
                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("Insert into InvLimits(Limits) values( '" + txtLevels.Text + "')", conn02);
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                    txtLevels.Text = "";
                    MessageBox.Show("Inventory limit set successful", "Limits", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                }

                LoadLimits();

            }
            else
            {
                using (SqlConnection conn01 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("update InvLimits set Limits='" + txtLevels.Text + "'", conn01);
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                    txtLevels.Text = "";
                    MessageBox.Show("Inventory limit set successful", "Limits", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   
                }

                LoadLimits();
            }


        }

        private void inventoryLimts_Load(object sender, EventArgs e)
        {
            LoadLimits();
        }

        public void LoadLimits()
        {
            using (SqlConnection conn01 = Program.conn())
            {
                SqlCommand cmd = new SqlCommand("SELECT ID  from InvLimits", conn01);
                cmd.CommandType = CommandType.Text;
                SqlDataReader dr = null;
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ID = (dr["ID"].ToString());
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
