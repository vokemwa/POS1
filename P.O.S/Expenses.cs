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
    public partial class Expenses : Form
    {
        string ID = "0";
        public Expenses()
        {
            InitializeComponent();
        }
        private void LoadList()
        {
            try
            {
                lstExpenses.Items.Clear();

                using (SqlConnection conn01 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ID, Description,Amount, DateIncured, incuredBy  from Expenses", conn01);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader dr = null;
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(dr["ID"].ToString());
                        lvi.SubItems.Add(dr["Description"].ToString());
                        lvi.SubItems.Add(dr["Amount"].ToString());
                        lvi.SubItems.Add(dr["incuredBy"].ToString());
                        lvi.SubItems.Add(DateTime.Parse(dr["DateIncured"].ToString()).ToString("dd, MMM yyy"));
                        lstExpenses.Items.Add(lvi);
                    }
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            string Description = "";
            string DateIncured="";
            string incuredBy = "";
            string Amount="";
            try
            {
                if (string.IsNullOrEmpty(txtDescription.Text))
                {
                    MessageBox.Show("Expense Description Required!", "Expense Description", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(dtpDate.Value.ToString()))
                {
                    MessageBox.Show("Date of expense required!", "Expense date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(txtTotals.Text))
                {
                    MessageBox.Show("Total amount Incured required!", "Total Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(txtIncuredBy.Text))
                {
                    MessageBox.Show("The person incured the expense is requred!", "Incured by", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (ID == "0")
                {
                    using (SqlConnection conn02 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("Insert into Expenses(Description,DateIncured,incuredBy,DoneBy,DateDone,DateModified,Amount) values( '" + txtDescription.Text.Replace("'", @"") + "', '" + dtpDate.Value.Date.ToString("yyyy-MM-dd") + "','" + txtIncuredBy.Text.Replace("'", @"") + "', '" + Program.username + "','" + DateTime.Now.ToString("yyyy-MM-dd") + "','" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + txtTotals.Text + "')", conn02);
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
                        SqlCommand cmd2 = new SqlCommand("select Description,DateIncured,incuredBy,Amount  from Expenses where ID='" + ID + "'", conn03);
                        cmd2.CommandType = CommandType.Text;
                        SqlDataReader dr = cmd2.ExecuteReader();

                        while (dr.Read())
                        {
                            Description = dr[0].ToString();
                            DateIncured = dr[1].ToString();
                            incuredBy = dr[2].ToString();
                            Amount = dr[3].ToString();

                        }
                    }

                    using (SqlConnection conn04 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("update Expenses set Description='" + txtDescription.Text.Replace("'", @"") + "',DateIncured='" + dtpDate.Value.Date.ToString("yyyy/MM/dd") + "',incuredBy='" + txtIncuredBy.Text.Replace("'", @"") + "',DateModified='" + DateTime.Now.ToString("yyyy/MM/dd") + "', Amount='" + txtTotals.Text + "' where ID=" + ID + "", conn04);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                        

                    string descr = "";

                    using (SqlConnection conn05 = Program.conn())
                    {
                        descr = "Expenses: DescriptionFrom- " + Description + ", DateIncuredFrom- " + DateIncured + ", IncuredByFrom- " + incuredBy + ", AmountFrom- " + Amount + ": DescriptionTo- " + txtDescription.Text.Replace("'", @"") + ", DateIncuredTo- " + dtpDate.Value.ToString() + ", IncuredByTo- " + txtIncuredBy.Text.Replace("'", @"") + ", AmountTo- " + txtTotals.Text + "";
                        SqlCommand cmd10 = new SqlCommand("Insert into ActivityLog(Description,DateDone,DoneBy) values('" + descr + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "', '" + Program.username + "')", conn05);
                        cmd10.CommandType = CommandType.Text;
                        cmd10.ExecuteNonQuery();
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

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Expenses_Load(object sender, EventArgs e)
        {
            LoadList();
        }

        private void clear()
        {
            try
            {
                ID = "0";
                txtDescription.Text = "";
                dtpDate.Text = "";
                txtTotals.Text = "";
                txtIncuredBy.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void lstExpenses_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstExpenses.Items.Count > 0)
                {
                    ID = lstExpenses.SelectedItems[0].SubItems[0].Text;
                    txtDescription.Text = lstExpenses.SelectedItems[0].SubItems[1].Text;
                    dtpDate.Text = lstExpenses.SelectedItems[0].SubItems[4].Text;
                    txtIncuredBy.Text = lstExpenses.SelectedItems[0].SubItems[3].Text;
                    txtTotals.Text = lstExpenses.SelectedItems[0].SubItems[2].Text;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtTotals_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtIncuredBy_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

