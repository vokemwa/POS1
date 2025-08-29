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
    public partial class frmstockAdjustment : Form
    {
        public frmstockAdjustment()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadList();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LoadList()
        {
            try
            {
                listView1.Items.Clear();
                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ID,ProductDesc, QuantityAvailable from ProductList ORDER BY dbo.ProductList.ProductDesc", conn02);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["QuantityAvailable"].ToString());
                        listView1.Items.Add(lvi);
                    }




                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void listView1_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.Items.Count > 0)
                {                   
                    textBox1.Text = listView1.SelectedItems[0].SubItems[2].Text;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            loadlistwithtxt();
        }

        private void loadlistwithtxt()
        {
            try
            {
                listView1.Items.Clear();
                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ID,ProductDesc, QuantityAvailable from ProductList where " +
                                                    "dbo.ProductList.ProductDesc LIKE '%" + txtsearch.Text + "%' ORDER BY dbo.ProductList.ProductDesc", conn02);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["QuantityAvailable"].ToString());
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
            try
            {
                string descr = "";
                double qty = 0;
                string InvNo="";

                if (string.IsNullOrEmpty(textBox1.Text))
                {
                    MessageBox.Show("The current available quantity is required!. Kindly click on the left list the product you want to adjust the quantity");
                    return;
                }

                if (string.IsNullOrEmpty(textBox2.Text))
                {
                    MessageBox.Show("Enter the quantity for adjustment");
                    return;
                }

                if (string.IsNullOrEmpty(txtPrice.Text))
                {
                    MessageBox.Show("Set the Buying price for the adjustment");
                    return;
                }
                qty = Convert.ToDouble(textBox1.Text) + Convert.ToDouble(textBox2.Text);

                if (qty<0)
                {
                    MessageBox.Show("The quantity available should not be less that zero (negative amount)");
                    textBox2.Text = "";
                    return;
                }
                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd8 = new SqlCommand("update ProductList set QuantityAvailable='" + qty + "',ModifiedBy='" + Program.username + "' where ID=" + listView1.SelectedItems[0].SubItems[0].Text + "", conn02);
                    cmd8.CommandType = CommandType.Text;
                    cmd8.ExecuteNonQuery();                   
                }

                using (SqlConnection saveStockAdjustment= Program.conn())
                {
                    SqlCommand stockAdjustment = new SqlCommand("insert into StockAdjustment(ProductID,CurrentStock,QuantityAdjusted,NetStock,DateAdjusted,AdjustedBy) values('" + listView1.SelectedItems[0].SubItems[0].Text + "', '" + textBox1.Text + "', '" + textBox2.Text + "', '" + qty + "', '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm tt") + "', '" + Program.username + "')", saveStockAdjustment);
                    stockAdjustment.CommandType = CommandType.Text;
                    stockAdjustment.ExecuteNonQuery();
                }

                using (SqlConnection conn027 = Program.conn())
                {
                    SqlCommand cmd4 = new SqlCommand("AutoGenerateNO", conn027);
                    cmd4.CommandType = CommandType.StoredProcedure;
                    SqlParameter retval = cmd4.Parameters.Add("@NOs", SqlDbType.VarChar, 100);
                    retval.Direction = ParameterDirection.Output;
                    cmd4.ExecuteNonQuery();
                    InvNo = retval.Value.ToString();
                }
                
                string descr1 = "Stock Adjustment";
                decimal TotalBuyingPrice = 0;
                TotalBuyingPrice=Convert.ToDecimal(txtPrice.Text) * Convert.ToDecimal(textBox2.Text);
                
                using (SqlConnection conn2 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("Insert into purchases(InvoiceNo,Quantity,UnitBuyingPrice,TotalBuyingPrice,ProductID,DoneBy,DateDone,PurchaseDate,Description) values( '" + InvNo + "', '" + textBox2.Text + "','" + txtPrice.Text + "','" + TotalBuyingPrice.ToString() + "','" + listView1.SelectedItems[0].SubItems[0].Text + "','" + Program.username + "','" + DateTime.Now.ToString("yyyy/MM/dd") + "','" + DateTime.Now.ToString("yyyy/MM/dd") + "','" + descr1 + "')", conn2);
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }


                descr = "Stock Adjustment: " + listView1.SelectedItems[0].SubItems[1].Text + " was adjusted from " + textBox1.Text + " to "+ qty + " on date: " + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")  + " ";

                using (SqlConnection conn026 = Program.conn())
                {
                    SqlCommand cmd10 = new SqlCommand("Insert into ActivityLog(Description,DateDone,DoneBy) values('" + descr + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "', '" + Program.username + "')", conn026);
                    cmd10.CommandType = CommandType.Text;
                    cmd10.ExecuteNonQuery();
                }

                LoadList();
                textBox2.Text = "";                
                textBox1.Text = "";
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
