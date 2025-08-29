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
    public partial class ProductList : Form
    {
        string ID = "0";
        public ProductList()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void ProductList_Load(object sender, EventArgs e)
        {
            loadCategories();
            LoadList();
            
        }

        private void loadCategories()
        {
            try
            {
                string query = "select CategoryName, ID from ProductCategory where IsActive=1";
                SqlDataAdapter da = new SqlDataAdapter(query, Program.conn());
                DataSet ds = new DataSet();
                da.Fill(ds, "Category");
                cboProductCategory.DisplayMember = "CategoryName";
                cboProductCategory.ValueMember = "ID";
                cboProductCategory.DataSource = ds.Tables["Category"];
                cboProductCategory.SelectedIndex = -1;
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            
        }

        private void LoadSubCategory()
        {

            try
            {
                string query = "SELECT dbo.ProductSubCategory.SubCatName,dbo.ProductSubCategory.ID" +
                                           " FROM dbo.ProductSubCategory where dbo.ProductSubCategory.CategoryID='" + cboProductCategory.SelectedValue + "' and dbo.ProductSubCategory.IsActive=1";
                SqlDataAdapter da = new SqlDataAdapter(query, Program.conn());
                DataSet ds = new DataSet();
                da.Fill(ds, "Category");
                cboSubCategory.DisplayMember = "SubCatName";
                cboSubCategory.ValueMember = "ID";
                cboSubCategory.DataSource = ds.Tables["Category"];
                cboSubCategory.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }

        private void cboProductCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadList();
            LoadSubCategory();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
            if(string.IsNullOrEmpty(cboProductCategory.Text))
            {
                MessageBox.Show("Select Category");
                return;
            }
            if (string.IsNullOrEmpty(cboSubCategory.Text))
            {
                MessageBox.Show("Select Sub Category");
                return;
            }
            if (string.IsNullOrEmpty(txtProdDescr.Text))
            {
                MessageBox.Show("Select Description");
                return;
            }
        
            if (string.IsNullOrEmpty(txtSP.Text))
            {
                MessageBox.Show("Set Selling Price");
                return;
            }
            string RecNo = "";

            SqlCommand cmd3 = new SqlCommand("select ProductDesc from ProductList where SerialNo='" + txtSerialNo.Text + "'", Program.conn());
            cmd3.CommandType = CommandType.Text;
            SqlDataReader dr3 = cmd3.ExecuteReader();
            if (dr3.HasRows)
            {
                while (dr3.Read())
                {
                    RecNo = dr3[0].ToString();
                }
                MessageBox.Show("The Serial Number Exists for " + RecNo + " product");
                return;
            }
           
                if (ID == "0")
                {
                    SqlCommand cmd = new SqlCommand("Insert into ProductList(ProductID,ProductSubCategoryID,ProductDesc,ReOrderLevel,SerialNo,SP,DoneBy,ModifiedBy,DateDone) values( '" + cboProductCategory.SelectedValue + "', '" + cboSubCategory.SelectedValue + "','" + txtProdDescr.Text + "','" + txtLevel.Text + "','" + txtSerialNo.Text + "','" + txtSP.Text + "', '" + Program.username + "','" + Program.username + "','" + DateTime.Now + "')", Program.conn());
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                    LoadList();
                    clear();
                    ID = "0";
                }
                else
                {
                    SqlCommand cmd = new SqlCommand("update ProductList set ProductID='" + cboProductCategory.SelectedValue + "', ProductSubCategoryID='" + cboSubCategory.SelectedValue + "',ProductDesc='" + txtProdDescr.Text + "',ReOrderLevel='" + txtLevel.Text + "',SerialNo='" + txtSerialNo.Text + "',SP='" + txtSP.Text + "',ModifiedBy='" + Program.username + "' where ID=" + ID + "", Program.conn());
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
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
                cboProductCategory.Text = "";
                cboSubCategory.Text = "";
                txtLevel.Text = "";
                txtProdDescr.Text = "";
                txtSerialNo.Text = "";
                txtSP.Text = "";
                cboProductCategory.SelectedIndex = -1;
                cboSubCategory.SelectedIndex = -1;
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

        private void LoadList()
        {
            try
            {
                lstProductList.Items.Clear();
                SqlCommand cmd = new SqlCommand("SELECT dbo.ProductList.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName, dbo.ProductList.ProductDesc, dbo.ProductList.ReOrderLevel," +
                                               "dbo.ProductList.SerialNo, dbo.ProductList.SP FROM dbo.ProductList INNER JOIN dbo.ProductCategory ON dbo.ProductList.ProductID = dbo.ProductCategory.ID INNER JOIN " +
                                               "dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID WHERE dbo.ProductCategory.ID='" + cboProductCategory.SelectedValue + "'", Program.conn());
                cmd.CommandType = CommandType.Text;
                SqlDataReader rdr = null;
                rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {

                    ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                    lvi.SubItems.Add(rdr["CategoryName"].ToString());
                    lvi.SubItems.Add(rdr["SubCatName"].ToString());
                    lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                    lvi.SubItems.Add(rdr["ReOrderLevel"].ToString());
                    lvi.SubItems.Add(rdr["SerialNo"].ToString());
                    lvi.SubItems.Add(rdr["SP"].ToString());
                    lstProductList.Items.Add(lvi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void LoadListCat()
        {
            try
            {
                lstProductList.Items.Clear();
                SqlCommand cmd = new SqlCommand("SELECT dbo.ProductList.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName, dbo.ProductList.ProductDesc, dbo.ProductList.ReOrderLevel," +
                                               "dbo.ProductList.SerialNo, dbo.ProductList.SP FROM dbo.ProductList INNER JOIN dbo.ProductCategory ON dbo.ProductList.ProductID = dbo.ProductCategory.ID INNER JOIN " +
                                               "dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID WHERE dbo.ProductCategory.ID='" + cboProductCategory.SelectedValue + "' AND dbo.ProductSubCategory.ID='" + cboSubCategory.SelectedValue + "'", Program.conn());
                cmd.CommandType = CommandType.Text;
                SqlDataReader rdr = null;
                rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {

                    ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                    lvi.SubItems.Add(rdr["CategoryName"].ToString());
                    lvi.SubItems.Add(rdr["SubCatName"].ToString());
                    lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                    lvi.SubItems.Add(rdr["ReOrderLevel"].ToString());
                    lvi.SubItems.Add(rdr["SerialNo"].ToString());
                    lvi.SubItems.Add(rdr["SP"].ToString());
                    lstProductList.Items.Add(lvi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void lstProductList_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstProductList.Items.Count > 0)
                {
                    ID = lstProductList.SelectedItems[0].SubItems[0].Text;
                    cboProductCategory.Text = lstProductList.SelectedItems[0].SubItems[1].Text;
                    cboSubCategory.Text = lstProductList.SelectedItems[0].SubItems[2].Text;
                    txtProdDescr.Text = lstProductList.SelectedItems[0].SubItems[3].Text;
                    txtLevel.Text = lstProductList.SelectedItems[0].SubItems[4].Text;
                    txtSerialNo.Text = lstProductList.SelectedItems[0].SubItems[5].Text;
                    txtSP.Text = lstProductList.SelectedItems[0].SubItems[6].Text;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void lstProductList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            //LoadListCat();
        }
    }
}
