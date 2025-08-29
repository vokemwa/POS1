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
    public partial class ProductCategory : Form
    {
        string ID = "0";
        string ID1 = "0";
        public ProductCategory()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string Cat = "";
            string Status = "";
            string DoneBy = "";

            try
            {
            if (string.IsNullOrEmpty(txtCategory.Text))
            {
                MessageBox.Show("Enter Category", "Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

                
                if (ID == "0")
                {
                    using (SqlConnection conn01 = Program.conn())
                    {
                        SqlCommand cmd11 = new SqlCommand("select * from productcategory where categoryname='" + txtCategory.Text + "'", conn01);
                        cmd11.CommandType = CommandType.Text;
                        SqlDataReader sdr = cmd11.ExecuteReader();
                        if (sdr.HasRows)
                        {
                            MessageBox.Show("The category you want to enter exists! You can either edit it from the list below or Enter a different one", "Category Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (SqlConnection conn02 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("Insert into productcategory(CategoryName,IsActive,DoneBy,DateDone) values( '" + txtCategory.Text.Replace("'", @"") + "', '" + checkBox1.Checked + "', '" + Program.username + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "' )", conn02);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                        
                    LoadList();
                    Clear();
                    ID = "0";
                }
                else
                {
                    using (SqlConnection conn03 = Program.conn())
                    {
                        SqlCommand cmd10 = new SqlCommand("select CategoryName,IsActive, DoneBy from productcategory where ID = " + ID + "", conn03);
                        cmd10.CommandType = CommandType.Text;
                        SqlDataReader dr10 = cmd10.ExecuteReader();
                        while (dr10.Read())
                        {
                            Cat = dr10[0].ToString();
                            Status = dr10[1].ToString();
                            DoneBy = dr10[2].ToString();
                        }
                    }


                    using (SqlConnection conn04 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("update productcategory set CategoryName='" + txtCategory.Text.Replace("'", @"") + "', IsActive='" + checkBox1.Checked + "', ModifiedBy='" + Program.username + "' where ID=" + ID + "", conn04);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                       

                    string descr = "";

                    using (SqlConnection conn05 = Program.conn())
                    {
                        descr = "Category Changes: Changed From: Cat- " + Cat + ", Status- " + Status + ", DoneBy-" + DoneBy + ": ChangedTo: Cat- " + txtCategory.Text + ", Status- " + checkBox1.Text + ", DoneBy- " + Program.username + "";
                        SqlCommand cmd11 = new SqlCommand("Insert into ActivityLog(Description,DateDone,DoneBy) values('" + descr + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "', '" + Program.username + "')", conn05);
                        cmd11.CommandType = CommandType.Text;
                        cmd11.ExecuteNonQuery();
                    }
                        

                    LoadList();
                    Clear();
                    ID = "0";
                }
                LoadCombo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            

        }
        private void Clear()
        {
            ID = "0";
            txtCategory.Text = "";
            //checkBox1.Checked = false;

        }

        private void LoadList()
        {

            try
            {
                lstPCategoryList.Items.Clear();

                using (SqlConnection conn06 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("Select * from productcategory order by categoryname asc", conn06);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["CategoryName"].ToString());
                        lvi.SubItems.Add(rdr["IsActive"].ToString());
                        lstPCategoryList.Items.Add(lvi);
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

        private void ProductCategory_Load(object sender, EventArgs e)
        {
            checkBox1.Checked = true;
            checkBox2.Checked = true;
            LoadList();
            LoadCombo();
            LoadList1();
        }

        private void LoadCombo()
        {
            using (SqlConnection conn07 = Program.conn())
            {
                string query = "select CategoryName, ID from ProductCategory where IsActive=1 order by CategoryName asc";
                SqlDataAdapter da = new SqlDataAdapter(query, conn07);
                DataSet ds = new DataSet();
                da.Fill(ds, "Category");
                cboProductCategory.DisplayMember = "CategoryName";
                cboProductCategory.ValueMember = "ID";
                cboProductCategory.DataSource = ds.Tables["Category"];
                cboProductCategory.SelectedIndex = -1;
            }
               
        }

        private void LoadList1()
        {
            try
            {
                lstProductSubList.Items.Clear();

                using (SqlConnection conn08 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT dbo.ProductSubCategory.ID, dbo.ProductSubCategory.CategoryID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName, dbo.ProductSubCategory.IsActive" +
                                                " FROM dbo.ProductCategory INNER JOIN dbo.ProductSubCategory ON dbo.ProductCategory.ID = dbo.ProductSubCategory.CategoryID WHERE dbo.ProductCategory.ID='" + cboProductCategory.SelectedValue + "' order by dbo.ProductSubCategory.SubCatName asc", conn08);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["CategoryID"].ToString());
                        lvi.SubItems.Add(rdr["CategoryName"].ToString());
                        lvi.SubItems.Add(rdr["SubCatName"].ToString());
                        lvi.SubItems.Add(rdr["IsActive"].ToString());
                        lstProductSubList.Items.Add(lvi);
                    }
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void lstPCategoryList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstPCategoryList_Click(object sender, EventArgs e)
        {
            Boolean fff;
            try
            {
                if (lstPCategoryList.Items.Count > 0)
                {
                    ID = lstPCategoryList.SelectedItems[0].SubItems[0].Text;
                    txtCategory.Text = lstPCategoryList.SelectedItems[0].SubItems[1].Text;
                    fff = Convert.ToBoolean(lstPCategoryList.SelectedItems[0].SubItems[2].Text);
                    checkBox1.Checked = fff;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string Category = "";
            string SubCategory = "";
            string Status = "";
            string DoneBy = "";
            try
            {
                if (string.IsNullOrEmpty(cboProductCategory.Text))
                {
                    MessageBox.Show("Select Product Category");
                    return;
                }
                if (string.IsNullOrEmpty(txtPSubCategory.Text))
                {
                    MessageBox.Show("Select Product Sub Category");
                    return;
                }

                if (ID1 == "0")
                {
                    using (SqlConnection conn09 = Program.conn())
                    {
                        SqlCommand cmd20 = new SqlCommand("select * from ProductSubCategory where CategoryID='" + cboProductCategory.SelectedValue + "' and SubCatName='" + txtPSubCategory.Text.Replace("'", @"") + "'", conn09);
                        cmd20.CommandType = CommandType.Text;
                        SqlDataReader sdr = cmd20.ExecuteReader();
                        if (sdr.HasRows)
                        {
                            MessageBox.Show("The Sub-category you want to enter exists! You can either edit it from the list below or Enter a different one", "Sub-Category Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (SqlConnection conn001 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("Insert into ProductSubCategory(CategoryID,SubCatName,IsActive,DoneBy,DateDone) values( '" + cboProductCategory.SelectedValue + "', '" + txtPSubCategory.Text.Replace("'", @"") + "','" + checkBox2.Checked + "', '" + Program.username + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "')", conn001);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                        
                    LoadList1();
                    txtPSubCategory.Text = "";
                    //clear();
                    ID1 = "0";
                }
                else
                {
                    using (SqlConnection conn002 = Program.conn())
                    {
                        SqlCommand cmd15 = new SqlCommand("SELECT dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName, dbo.ProductSubCategory.IsActive, dbo.ProductSubCategory.DoneBy " +
                    "FROM dbo.ProductCategory INNER JOIN dbo.ProductSubCategory ON dbo.ProductCategory.ID = dbo.ProductSubCategory.CategoryID where dbo.ProductSubCategory.ID = " + ID1 + "", conn002);
                        cmd15.CommandType = CommandType.Text;
                        SqlDataReader dr15 = cmd15.ExecuteReader();
                        while (dr15.Read())
                        {
                            Category = dr15[0].ToString();
                            SubCategory = dr15[1].ToString();
                            Status = dr15[2].ToString();
                            DoneBy = dr15[3].ToString();
                        }
                    }

                    using (SqlConnection conn003 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("update ProductSubCategory set CategoryID='" + cboProductCategory.SelectedValue + "', SubCatName='" + txtPSubCategory.Text.Replace("'", @"") + "',IsActive='" + checkBox2.Checked + "', modifiedby='" + Program.username + "' where ID=" + ID1 + "", conn003);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                       

                    string descr = "";

                    using (SqlConnection conn004 = Program.conn())
                    {
                        descr = "SubCategory Changes: Changed From: Cat- " + Category + ", SubCategory-" + SubCategory + ", Status- " + Status + ", DoneBy-" + DoneBy + ": ChangedTo: Cat- " + cboProductCategory.Text + ", SubCategory- " + txtPSubCategory.Text + " Status- " + checkBox1.Text + ", DoneBy- " + Program.username + "";
                        SqlCommand cmd11 = new SqlCommand("Insert into ActivityLog(Description,DateDone,DoneBy) values('" + descr + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "', '" + Program.username + "')", conn004);
                        cmd11.CommandType = CommandType.Text;
                        cmd11.ExecuteNonQuery();
                    }
                       

                    LoadList1();
                    txtPSubCategory.Text = "";
                    //clear();
                    ID1 = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboProductCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lstProductSubList.Items.Clear();
                txtPSubCategory.Text = "";

                using (SqlConnection conn005 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT dbo.ProductSubCategory.ID, dbo.ProductSubCategory.CategoryID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName,dbo.ProductSubCategory.IsActive" +
                                               " FROM dbo.ProductCategory INNER JOIN dbo.ProductSubCategory ON dbo.ProductCategory.ID = dbo.ProductSubCategory.CategoryID WHERE dbo.ProductCategory.ID='" + cboProductCategory.SelectedValue + "' order by dbo.ProductSubCategory.SubCatName asc", conn005);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["CategoryID"].ToString());
                        lvi.SubItems.Add(rdr["CategoryName"].ToString());
                        lvi.SubItems.Add(rdr["SubCatName"].ToString());
                        lvi.SubItems.Add(rdr["IsActive"].ToString());
                        lstProductSubList.Items.Add(lvi);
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
            clear();
        }
        private void clear()
        {
            ID1 = "0";
            cboProductCategory.Text = "";
            txtPSubCategory.Text = "";
            cboProductCategory.SelectedIndex = -1;
            checkBox2.Checked = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lstProductSubList_Click(object sender, EventArgs e)
        {
            Boolean fff;
            try
            {
                if (lstProductSubList.Items.Count > 0)
                {
                    ID1 = lstProductSubList.SelectedItems[0].SubItems[0].Text;
                    cboProductCategory.Text = lstProductSubList.SelectedItems[0].SubItems[2].Text;
                    txtPSubCategory.Text = lstProductSubList.SelectedItems[0].SubItems[3].Text;
                    fff = Convert.ToBoolean(lstProductSubList.SelectedItems[0].SubItems[4].Text);
                    checkBox2.Checked = fff;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
