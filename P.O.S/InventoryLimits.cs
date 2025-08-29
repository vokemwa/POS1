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
    public partial class InventoryLimits : Form
    {
        public InventoryLimits()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose();
            login frmlogin = new login();
            frmlogin.Dispose();
            frmMain frm = new frmMain();
            frm.ShowDialog();
            

        }

        private void InventoryLimits_Load(object sender, EventArgs e)
        {
            listView1.Items.Clear();

            using (SqlConnection conn01 = Program.conn())
            {
                SqlCommand cmd = new SqlCommand("[InventoryLimits]", Program.conn());
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader rdr = null;
                rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    ListViewItem lvi = new ListViewItem(rdr["ProductDesc"].ToString());
                    lvi.SubItems.Add(rdr["QuantityAvailable"].ToString());
                    listView1.Items.Add(lvi);
                }
            }
              
        }
           

    }
}
