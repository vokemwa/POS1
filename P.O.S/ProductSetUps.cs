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
    public partial class ProductSetUps : Form
    {
        string ProductID = "0";
        string ProductIDToSaveInMenu = "0";
        string MenuID = "0";
        string PMenuID = "0";
        string MenuIDSave = "0";        
        string ID2 = "0";
        double sum = 0;
        string ID = "0";
        string ID1 = "0";
        DateTime TodayDate = DateTime.Now;
        public ProductSetUps()
        {
            InitializeComponent();
        }        

       
        private void txtProdDescr_TextChanged(object sender, EventArgs e)
        {           
                txtDesc.Text = txtProdDescr.Text;            
        }

        private void ProductSetUps_Load(object sender, EventArgs e)
        {
            lstProductList.Items.Clear();
            loadCategories();
            LoadList();           
            loadMenuProducts();
            loadMenuPList();            
            LoadListQuantifiers();
            LoadQuantifiersCombo();
            LoadQuantifiersMenuCombo();
            //addstock
            //LoadPurchases();
            LoadComboSupp();          
            LoadComboQuantifier();            
            LoadProducts();
            
        }
       
        private void LoadComboQuantifier()
        {
            try
            {
                using (SqlConnection conn001 = Program.conn())
                {
                    string query = "select Descr, ID from Quatifiers where isactive=1 order by ID asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn001);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Quantifier");
                    cboQuantifier.DisplayMember = "Descr";
                    cboQuantifier.ValueMember = "ID";
                    cboQuantifier.DataSource = ds.Tables["Quantifier"];
                    //cboQuantifier.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void LoadComboSupp()
        {
            try
            {
                using (SqlConnection conn003 = Program.conn())
                {
                    string query = "select FullNames, ID from Suppliers where IsActive=1 order by FullNames asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn003);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Supplier");
                    cboSupplier.DisplayMember = "FullNames";
                    cboSupplier.ValueMember = "ID";
                    cboSupplier.DataSource = ds.Tables["Supplier"];
                    cboSupplier.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection conn008 = Program.conn())
                {
                    string query = "SELECT distinct dbo.ProductList.ProductDesc, dbo.ProductList.ID FROM dbo.ProductList INNER JOIN " +
                               "dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID " +
                               "where dbo.ProductList.IsActive = 1 order by dbo.ProductList.ProductDesc asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn008);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Product");
                    cboProductList.Properties.DisplayMember = "ProductDesc";
                    cboProductList.Properties.ValueMember = "ID";
                    cboProductList.Properties.DataSource = ds.Tables["Product"];
                    cboProductList.EditValue = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void loadMenuPList()
        {
            try
            {
                lstmenuView.Items.Clear();

                using (SqlConnection conn16 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT dbo.MenuItems.ID, dbo.MenuItems.Description, dbo.MenuItems.SNo, dbo.ProductList.ProductDesc, " +
                               "dbo.MenuItems.QuantityMeasure,dbo.MenuItems.SP,dbo.MenuItems.IsActive,dbo.MenuItems.ProductListID,dbo.MenuItems.wp, dbo.MenuItems.VAT FROM dbo.ProductList INNER JOIN dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID where dbo.MenuItems.IsMainProduct!= '"+ true +"' order by dbo.MenuItems.Description asc", conn16);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["Description"].ToString());
                        lvi.SubItems.Add(rdr["SNo"].ToString());
                        //lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["QuantityMeasure"].ToString());
                        lvi.SubItems.Add(rdr["SP"].ToString());
                        lvi.SubItems.Add(rdr["IsActive"].ToString());
                        lvi.SubItems.Add(rdr["ProductListID"].ToString());
                        lvi.SubItems.Add(rdr["wp"].ToString());
                        lvi.SubItems.Add(rdr["VAT"].ToString());
                        lstmenuView.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void loadCategories()
        {
            try
            {
                using (SqlConnection conn18 = Program.conn())
                {
                    string query = "select CategoryName, ID from ProductCategory where IsActive=1 order by CategoryName asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn18);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Category");
                    cboProductCategory.DisplayMember = "CategoryName";
                    cboProductCategory.ValueMember = "ID";
                    cboProductCategory.DataSource = ds.Tables["Category"];
                    cboProductCategory.SelectedIndex = -1;
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }
        private void loadMenuProducts()
        {
            try
            {
                using (SqlConnection conn1111 = Program.conn())
                {                  

                    string query = "SELECT dbo.ProductList.ProductDesc, dbo.ProductList.ID FROM dbo.ProductList where IsVariant=1 order by dbo.ProductList.ProductDesc asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn1111);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "ProductDesc");
                    cboMenuProd.DisplayMember = "ProductDesc";
                    cboMenuProd.ValueMember = "ID";
                    cboMenuProd.DataSource = ds.Tables["ProductDesc"];
                    cboMenuProd.SelectedIndex = -1;
                }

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
                lstProductList.Items.Clear();
                using (SqlConnection conn12 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand(
                    //    "SELECT dbo.ProductList.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.subcatname, dbo.ProductList.ProductDesc, dbo.ProductList.ReOrderLevel, dbo.MenuItems.ID AS MenuID, dbo.MenuItems.Description, dbo.Quatifiers.Descr, dbo.MenuItems.SP, dbo.MenuItems.SNo, dbo.MenuItems.IsActive, dbo.MenuItems.WP, dbo.MenuItems.IsActive,dbo.ProductList.IsVariant  " +
                    //"FROM   dbo.ProductList INNER JOIN dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID AND dbo.ProductList.ID = dbo.MenuItems.ProductListID INNER JOIN dbo.ProductCategory ON dbo.ProductList.ProductID = dbo.ProductCategory.ID INNER JOIN " +
                    //"dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID INNER JOIN dbo.Quatifiers ON dbo.MenuItems.QuantityMeasure = dbo.Quatifiers.ID where dbo.ProductSubCategory.IsActive=1 and dbo.ProductList.ProductDesc=dbo.MenuItems.Description order by dbo.ProductList.ProductDesc asc"

                    "SELECT dbo.ProductList.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName, " +
                    "dbo.ProductList.ProductDesc, dbo.ProductList.ReOrderLevel, dbo.MenuItems.ID AS MenuID, dbo.MenuItems.Description, " +
                    "dbo.Quatifiers.Descr, dbo.MenuItems.SP, dbo.MenuItems.SNo, dbo.MenuItems.IsActive, dbo.MenuItems.WP, dbo.MenuItems.IsActive AS Expr1, "+
                    "dbo.ProductList.IsVariant, dbo.MenuItems.VAT  FROM   dbo.ProductList INNER JOIN " +
                    "dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID AND dbo.ProductList.ID = dbo.MenuItems.ProductListID AND "+
                    "dbo.ProductList.ProductDesc = dbo.MenuItems.Description INNER JOIN "+
                    "dbo.Quatifiers ON dbo.MenuItems.QuantityMeasure = dbo.Quatifiers.ID LEFT OUTER JOIN "+
                    "dbo.ProductCategory ON dbo.ProductList.ProductID = dbo.ProductCategory.ID LEFT OUTER JOIN "+
                    "dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID "+
                    "ORDER BY dbo.ProductList.ProductDesc"
                    , conn12);

                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        
                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["CategoryName"].ToString());
                        lvi.SubItems.Add(rdr["SubCatName"].ToString());
                        lvi.SubItems.Add(rdr["ReOrderLevel"].ToString());
                        lvi.SubItems.Add(rdr["MenuID"].ToString());
                        lvi.SubItems.Add(rdr["Description"].ToString());
                        lvi.SubItems.Add(rdr["SP"].ToString());
                        lvi.SubItems.Add(rdr["SNo"].ToString());
                        lvi.SubItems.Add(rdr["wp"].ToString());
                        lvi.SubItems.Add(rdr["Descr"].ToString());
                        lvi.SubItems.Add(rdr["IsActive"].ToString());
                        lvi.SubItems.Add(rdr["IsVariant"].ToString());
                        lvi.SubItems.Add(rdr["VAT"].ToString());
                        lstProductList.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void LoadListWithCategory()
        {
            try
            {
                if (ProductID == "0")
                {
                    lstProductList.Items.Clear();
                    using (SqlConnection conn12 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("SELECT dbo.ProductList.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.subcatname, dbo.ProductList.ProductDesc, dbo.ProductList.ReOrderLevel, dbo.MenuItems.ID AS MenuID, dbo.MenuItems.Description, dbo.Quatifiers.Descr, dbo.MenuItems.SP, dbo.MenuItems.SNo, dbo.MenuItems.IsActive, dbo.MenuItems.WP,dbo.ProductList.IsVariant, dbo.MenuItems.VAT " +
                        "FROM   dbo.ProductList INNER JOIN dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID AND dbo.ProductList.ID = dbo.MenuItems.ProductListID INNER JOIN dbo.ProductCategory ON dbo.ProductList.ProductID = dbo.ProductCategory.ID INNER JOIN " +
                        "dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID INNER JOIN dbo.Quatifiers ON dbo.MenuItems.QuantityMeasure = dbo.Quatifiers.ID where dbo.ProductCategory.ID='" + cboProductCategory.SelectedValue + "' and dbo.ProductSubCategory.IsActive=1 and dbo.ProductList.ProductDesc=dbo.MenuItems.Description order by dbo.ProductList.ProductDesc asc", conn12);

                        cmd.CommandType = CommandType.Text;
                        SqlDataReader rdr = null;
                        rdr = cmd.ExecuteReader();
                        while (rdr.Read())
                        {

                            ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                            lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                            lvi.SubItems.Add(rdr["CategoryName"].ToString());
                            lvi.SubItems.Add(rdr["SubCatName"].ToString());
                            lvi.SubItems.Add(rdr["ReOrderLevel"].ToString());
                            lvi.SubItems.Add(rdr["MenuID"].ToString());
                            lvi.SubItems.Add(rdr["Description"].ToString());
                            lvi.SubItems.Add(rdr["SP"].ToString());
                            lvi.SubItems.Add(rdr["SNo"].ToString());
                            lvi.SubItems.Add(rdr["wp"].ToString());
                            lvi.SubItems.Add(rdr["Descr"].ToString());
                            lvi.SubItems.Add(rdr["IsActive"].ToString());
                            lvi.SubItems.Add(rdr["IsVariant"].ToString());
                            lvi.SubItems.Add(rdr["VAT"].ToString());
                            lstProductList.Items.Add(lvi);
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void LoadListWithSubCategory()
        {
            try
            {
                if (ProductID == "0")
                {
                    lstProductList.Items.Clear();
                    using (SqlConnection conn12 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("SELECT dbo.ProductList.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.subcatname, dbo.ProductList.ProductDesc, dbo.ProductList.ReOrderLevel, dbo.MenuItems.ID AS MenuID, dbo.MenuItems.Description, dbo.Quatifiers.Descr, dbo.MenuItems.SP, dbo.MenuItems.SNo, dbo.MenuItems.IsActive, dbo.MenuItems.WP,dbo.ProductList.IsVariant, dbo.MenuItems.VAT " +
                        "FROM   dbo.ProductList INNER JOIN dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID AND dbo.ProductList.ID = dbo.MenuItems.ProductListID INNER JOIN dbo.ProductCategory ON dbo.ProductList.ProductID = dbo.ProductCategory.ID INNER JOIN " +
                        "dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID INNER JOIN dbo.Quatifiers ON dbo.MenuItems.QuantityMeasure = dbo.Quatifiers.ID where dbo.ProductCategory.ID='" + cboProductCategory.SelectedValue + "' and dbo.ProductSubCategory.ID='" + cboSubCategory.SelectedValue + "' and dbo.ProductSubCategory.IsActive=1 and dbo.ProductList.ProductDesc=dbo.MenuItems.Description order by dbo.ProductList.ProductDesc asc", conn12);

                        cmd.CommandType = CommandType.Text;
                        SqlDataReader rdr = null;
                        rdr = cmd.ExecuteReader();
                        while (rdr.Read())
                        {

                            ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                            lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                            lvi.SubItems.Add(rdr["CategoryName"].ToString());
                            lvi.SubItems.Add(rdr["SubCatName"].ToString());
                            lvi.SubItems.Add(rdr["ReOrderLevel"].ToString());
                            lvi.SubItems.Add(rdr["MenuID"].ToString());
                            lvi.SubItems.Add(rdr["Description"].ToString());
                            lvi.SubItems.Add(rdr["SP"].ToString());
                            lvi.SubItems.Add(rdr["SNo"].ToString());
                            lvi.SubItems.Add(rdr["wp"].ToString());
                            lvi.SubItems.Add(rdr["Descr"].ToString());
                            lvi.SubItems.Add(rdr["IsActive"].ToString());
                            lvi.SubItems.Add(rdr["IsVariant"].ToString());
                            lvi.SubItems.Add(rdr["VAT"].ToString());
                            lstProductList.Items.Add(lvi);
                        }
                    }
                }
                    

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void cboProductCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSubCategory();
            LoadListWithCategory();        

        }
        private void LoadSubCategory()
        {

            try
            {
                using (SqlConnection conn06 = Program.conn())
                {
                    string query = "SELECT dbo.ProductSubCategory.SubCatName,dbo.ProductSubCategory.ID" +
                                           " FROM dbo.ProductSubCategory where dbo.ProductSubCategory.ProductCategoryID='" + cboProductCategory.SelectedValue + "' and dbo.ProductSubCategory.IsActive=1 order by dbo.ProductSubCategory.SubCatName asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn06);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Category");
                    cboSubCategory.DisplayMember = "SubCatName";
                    cboSubCategory.ValueMember = "ID";
                    cboSubCategory.DataSource = ds.Tables["Category"];
                    cboSubCategory.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void LoadListQuantifiers()
        {
            try
            {
                lstQoM.Items.Clear();

                using (SqlConnection conn13 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("select * from Quatifiers order by Descr asc", conn13);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["Descr"].ToString());
                        lvi.SubItems.Add(rdr["Quantity"].ToString());
                        lvi.SubItems.Add(rdr["IsActive"].ToString());
                        lstQoM.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void LoadQuantifiersCombo()
        {
            try

            {
                using (SqlConnection conn15 = Program.conn())
                {
                    string query = "select Descr, ID from Quatifiers where IsActive=1 order by ID asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn15);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Description");
                    cboQoM.DisplayMember = "Descr";
                    cboQoM.ValueMember = "ID";
                    cboQoM.DataSource = ds.Tables["Description"];
                    //cboQoM.SelectedIndex = -1;
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }

        private void LoadQuantifiersMenuCombo()
        {
            try
               

            {
                using (SqlConnection conn15 = Program.conn())
                {
                    string query = "select Descr, ID from Quatifiers where IsActive=1 order by ID asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn15);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Description");
                    txtMenuQoM.DisplayMember = "Descr";
                    txtMenuQoM.ValueMember = "ID";
                    txtMenuQoM.DataSource = ds.Tables["Description"];
                    //txtMenuQoM.SelectedIndex = -1;
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }

        private void cboSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadListWithSubCategory();
            
        }

        private void lstProductList_Click(object sender, EventArgs e)
        {
            Boolean IsActiveStatus;
            Boolean IsVariant;
            btnSave.Text = "Edit";
            
            try
            {
                if (lstProductList.Items.Count > 0)
                {
                   // cboProductCategory.SelectedIndex = -1;
                   //cboSubCategory.SelectedIndex = -1;

                    ProductID = lstProductList.SelectedItems[0].SubItems[0].Text;
                    MenuID = lstProductList.SelectedItems[0].SubItems[5].Text;
                    txtProdDescr.Text = lstProductList.SelectedItems[0].SubItems[1].Text;
                    cboProductCategory.Text = lstProductList.SelectedItems[0].SubItems[2].Text;
                    cboSubCategory.Text = lstProductList.SelectedItems[0].SubItems[3].Text;                   
                    txtDesc.Text = lstProductList.SelectedItems[0].SubItems[6].Text;
                    txtSP.Text = lstProductList.SelectedItems[0].SubItems[7].Text;
                    txtSerialNo.Text = lstProductList.SelectedItems[0].SubItems[8].Text;
                    txtwholesale.Text = lstProductList.SelectedItems[0].SubItems[9].Text;
                    cboQoM.Text = lstProductList.SelectedItems[0].SubItems[10].Text;
                    IsActiveStatus = Convert.ToBoolean(lstProductList.SelectedItems[0].SubItems[11].Text);
                    chkIsActive.Checked = IsActiveStatus;
                    IsVariant = Convert.ToBoolean(lstProductList.SelectedItems[0].SubItems[12].Text);
                    chkVariations.Checked = IsVariant;
                    txtVat.Text= lstProductList.SelectedItems[0].SubItems[13].Text;

                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

    

        private void Clear()
        {
            ProductID = "0";
            ProductIDToSaveInMenu = "0";
            MenuID = "0";
            cboProductCategory.SelectedIndex = -1;
            cboSubCategory.SelectedIndex = -1;
            txtProdDescr.Text = "";            
            txtSerialNo.Text = "";
            txtDescr.Text = "";
            txtSP.Text = "";
            txtwholesale.Text = "0";
            //cboQoM.Text = "";
            //cboQoM.SelectedIndex = -1;
            LoadQuantifiersCombo();
            checkBox3.Checked = false;
            txtVat.Text = "0";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            Clear();
            LoadList();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                using (SqlConnection conn0010 = Program.conn())
                {
                    SqlCommand cmd4 = new SqlCommand("SNO", conn0010);
                    cmd4.CommandType = CommandType.StoredProcedure;
                    SqlParameter retval = cmd4.Parameters.Add("@SNO", SqlDbType.VarChar, 100);
                    retval.Direction = ParameterDirection.Output;
                    cmd4.ExecuteNonQuery();

                    txtSerialNo.Text = retval.Value.ToString();
                }

            }
            else
            {
                txtSerialNo.Text = "";
            }
        }

        private void btnmenuclose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void lstmenuView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstmenuView_Click(object sender, EventArgs e)
        {
            Boolean IsActiveStatus;
            

            try
            {
                if (lstmenuView.Items.Count > 0)
                {
                    PMenuID = lstmenuView.SelectedItems[0].SubItems[0].Text;
                    txtmenudescriptions.Text = lstmenuView.SelectedItems[0].SubItems[1].Text;
                    txtmenuSNO.Text = lstmenuView.SelectedItems[0].SubItems[2].Text;
                    cboMenuProd.SelectedValue = lstmenuView.SelectedItems[0].SubItems[6].Text;
                    txtMenuQoM.SelectedValue = lstmenuView.SelectedItems[0].SubItems[3].Text;
                    txtmenuSP.Text = lstmenuView.SelectedItems[0].SubItems[4].Text;
                    IsActiveStatus = Convert.ToBoolean(lstmenuView.SelectedItems[0].SubItems[5].Text);
                    chkmenuActive.Checked = IsActiveStatus;                                       
                    txtmenuWP.Text = lstmenuView.SelectedItems[0].SubItems[7].Text;
                    txtVAT1.Text = lstmenuView.SelectedItems[0].SubItems[8].Text;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnmenusave_Click(object sender, EventArgs e)
        { 
            try
            {
                if (string.IsNullOrEmpty(cboMenuProd.Text))
                {
                    MessageBox.Show("Select Product");
                    return;
                }
                if (string.IsNullOrEmpty(txtmenudescriptions.Text))
                {
                    MessageBox.Show("Enter Menu Description");
                    return;
                }
                if (string.IsNullOrEmpty(txtMenuQoM.Text))
                {
                    MessageBox.Show("Enter Quantity of Measure");
                    return;
                }
                if (string.IsNullOrEmpty(txtmenuSP.Text))
                {
                    MessageBox.Show("Enter Selling Price");
                    return;
                }
                if (string.IsNullOrEmpty(txtmenuWP.Text))
                {
                    MessageBox.Show("Enter wholesale Price");
                    return;
                }
                if (string.IsNullOrEmpty(txtmenuSNO.Text))
                {
                    MessageBox.Show("Enter Serial Number");
                    return;
                }
                if (string.IsNullOrEmpty(txtVAT1.Text))
                {
                    MessageBox.Show("Enter VAT");
                    return;
                }

                if (PMenuID == "0")
                {
                    using (SqlConnection conn07 = Program.conn())
                    {
                        SqlCommand cmd4 = new SqlCommand("select * from MenuItems where Description='" + txtmenudescriptions.Text.Replace("'", @"") + "'", conn07);
                        cmd4.CommandType = CommandType.Text;
                        SqlDataReader dr4 = cmd4.ExecuteReader();
                        if (dr4.HasRows)
                        {
                            MessageBox.Show("The Description of the menu item Exists for another product");
                            return;
                        }
                    }

                }

                if(PMenuID == "0")
                {
                    using (SqlConnection conn08 = Program.conn())
                    {
                        string RecNos = "";
                        SqlCommand cmd3 = new SqlCommand("select Description from MenuItems where SNo='" + txtmenuSNO.Text + "'", conn08);
                        cmd3.CommandType = CommandType.Text;
                        SqlDataReader dr3 = cmd3.ExecuteReader();
                        if (dr3.HasRows)
                        {
                            while (dr3.Read())
                            {
                                RecNos = dr3[0].ToString();
                            }
                            MessageBox.Show("The Serial Number Exists for " + RecNos + " product");
                            return;
                        }
                    }
                }
                if(PMenuID == "0")
                {
                    using (SqlConnection conn09 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("Insert into MenuItems(ProductListID,Description,QuantityMeasure,SP,SNo,IsActive,IsMainProduct,wp,DoneBy,DateDone,VAT) values( '" + cboMenuProd.SelectedValue + "', '" + txtmenudescriptions.Text.Replace("'", @"") + "','" + txtMenuQoM.SelectedValue + "', '" + txtmenuSP.Text + "', '" + txtmenuSNO.Text + "', '" + chkmenuActive.Checked + "', '" + false + "', '" + txtmenuWP.Text + "', '" + Program.username + "', '" + TodayDate.ToString("yyyy/MM/dd HH:mm:ss") + "', '" + txtVAT1.Text + "')", conn09);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();                        
                        loadMenuPList();
                        clearMenuItems();

                        MessageBox.Show("The menu item was saved successfully");

                        return;
                    }
                }


                if (PMenuID != "0")
                {
                    using (SqlConnection conn33 = Program.conn())
                    {
                        string RecNos = "";
                        SqlCommand cmd3 = new SqlCommand("select Description from MenuItems where SNo='" + txtmenuSNO.Text + "' and ID != '" + PMenuID + "'", conn33);
                        cmd3.CommandType = CommandType.Text;
                        SqlDataReader dr3 = cmd3.ExecuteReader();
                        if (dr3.HasRows)
                        {
                            while (dr3.Read())
                            {
                                RecNos = dr3[0].ToString();
                            }
                            MessageBox.Show("The Serial Number Exists for " + RecNos + " product");
                            return;
                        }
                    }

                    using (SqlConnection conn002 = Program.conn())
                        {
                            SqlCommand cmd5 = new SqlCommand("[UpdateProductDetails]", conn002);
                            cmd5.CommandType = CommandType.StoredProcedure;
                            cmd5.Parameters.AddWithValue("@ID", PMenuID);
                            cmd5.Parameters.AddWithValue("@ProductListID", cboMenuProd.SelectedValue);
                            cmd5.Parameters.AddWithValue("@Description", txtmenudescriptions.Text);
                            cmd5.Parameters.AddWithValue("@QuantityMeasure", txtMenuQoM.SelectedValue);
                            cmd5.Parameters.AddWithValue("@SP", txtmenuSP.Text);
                            cmd5.Parameters.AddWithValue("@SNo", txtmenuSNO.Text);
                            cmd5.Parameters.AddWithValue("@IsActive", chkmenuActive.Checked);
                            cmd5.Parameters.AddWithValue("@wp", txtmenuWP.Text);
                            cmd5.Parameters.AddWithValue("@UserName", Program.username);
                            cmd5.Parameters.AddWithValue("@VAT", txtVAT1.Text);

                        cmd5.ExecuteNonQuery();

                        MessageBox.Show("The menu item was Edited successfully");
                        loadMenuPList();
                        clearMenuItems();
                        return;
                    }
                    
                }                

                

            }
            catch (Exception)
            {

                
            }
        }

        private void chkmenuautosno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmenuautosno.Checked == true)
            {
                using (SqlConnection conn0010 = Program.conn())
                {
                    SqlCommand cmd4 = new SqlCommand("SNO", conn0010);
                    cmd4.CommandType = CommandType.StoredProcedure;
                    SqlParameter retval = cmd4.Parameters.Add("@SNO", SqlDbType.VarChar, 100);
                    retval.Direction = ParameterDirection.Output;
                    cmd4.ExecuteNonQuery();

                    txtmenuSNO.Text = retval.Value.ToString();
                }

            }
            else
            {
                txtmenuSNO.Text = "";
            }
        }

       
       

        private void lstQoM_Click(object sender, EventArgs e)
        {
            Boolean IsActive;
            try
            {
                if (lstQoM.Items.Count > 0)
                {
                    ID2 = lstQoM.SelectedItems[0].SubItems[0].Text;
                    txtDescr.Text = lstQoM.SelectedItems[0].SubItems[1].Text;
                    txtquantity.Text = lstQoM.SelectedItems[0].SubItems[2].Text;
                    IsActive = Convert.ToBoolean(lstQoM.SelectedItems[0].SubItems[3].Text);
                    chkIsActiveQoM.Checked = IsActive;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSaveQoM_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtDescr.Text))
                {
                    MessageBox.Show("Provide Description");
                    return;
                }
                if (string.IsNullOrEmpty(txtquantity.Text))
                {
                    MessageBox.Show("Provide Quantity");
                    return;
                }

                if (ID2 == "0")
                {
                    using (SqlConnection conn008 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("Insert into Quatifiers(Descr,Quantity, IsActive, Count) values( '" + txtDescr.Text.Replace("'", @"") + "', '" + txtquantity.Text + "', '" + chkIsActiveQoM.Checked + "', 1)", conn008);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    //LoadListQuantifiers();
                    //LoadComboQuantifier();
                    //LoadQuantifiersMenuCombo();
                    //LoadComboQuantifier();
                    txtquantity.Text = "";
                    txtDescr.Text = "";                    
                    ID2 = "0";
                }
                else
                {
                    using (SqlConnection conn009 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("update Quatifiers set Descr='" + txtDescr.Text + "', Quantity='" + txtquantity.Text.Replace("'", @"") + "', IsActive='" + chkIsActiveQoM.Checked + "' where ID=" + ID2 + "", conn009);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    //LoadListQuantifiers();
                    //LoadComboQuantifier();
                    //LoadQuantifiersMenuCombo();
                    //LoadComboQuantifier();
                    txtquantity.Text = "";
                    txtDescr.Text = "";                
                    ID2 = "0";
                }

                LoadListQuantifiers();
                LoadQuantifiersCombo();
                LoadComboQuantifier();
                LoadQuantifiersMenuCombo();
                LoadComboQuantifier();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void clearMenuItems()
        {
            try
            {
                PMenuID = "0";                
                txtmenudescriptions.Text = "";                              
                txtMenuQoM.SelectedIndex = -1;
                cboMenuProd.SelectedIndex = -1;
                txtmenuSNO.Text = "";
                txtmenuSP.Text = "";              
                txtmenuWP.Text = "";
                LoadQuantifiersMenuCombo();
                txtVAT1.Text = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void btnClearQoM_Click(object sender, EventArgs e)
        {
            txtquantity.Text = "";
            txtDescr.Text = "";
            chkIsActiveQoM.Checked = false;
        }

        private void btnCloseQoM_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnmenuclear_Click(object sender, EventArgs e)
        {
            clearMenuItems();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {            
            //if (string.IsNullOrEmpty(cboSupplier.Text))
            //{
            //    MessageBox.Show("Select Supplier");
            //    return;
            //}
            if (string.IsNullOrEmpty(cboProductList.Text))
            {
                MessageBox.Show("Select Product");
                return;
            }

            if (string.IsNullOrEmpty(txtInvNo.Text))
            {
                MessageBox.Show("Set Invoice Number");
                return;
            }
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Set Quantity");
                return;
            }
            if (string.IsNullOrEmpty(txtUnitPrice.Text))
            {
                MessageBox.Show("Set Unit Price");
                return;
            }
            if (string.IsNullOrEmpty(txtTPrice.Text))
            {
                MessageBox.Show("Set Total Price");
                return;
            }
            if (string.IsNullOrEmpty(cboQuantifier.Text))
            {
                MessageBox.Show("Select Quantifier");
                return;
            }

            if (dataGridView1.Rows.Count > 0)
            {
                foreach (DataGridViewRow rows in dataGridView1.Rows)
                {
                    if ((txtInvNo.Text == rows.Cells[dataGridView1.Columns["Column1"].Index].Value.ToString()) && (cboProductList.EditValue.ToString() == rows.Cells[dataGridView1.Columns["Column9"].Index].Value.ToString()))
                    {
                        MessageBox.Show("The Invoice Number Exist for the same product");
                        return;
                    }

                }
            }

            int rowIndex = this.dataGridView1.Rows.Add();
            var row = this.dataGridView1.Rows[rowIndex];

            string quantifier = "";
            double qty1 = 0;

            using (SqlConnection conn04 = Program.conn())
            {
                SqlCommand cmd2 = new SqlCommand("select quantity  from Quatifiers where ID='" + cboQuantifier.SelectedValue + "'", conn04);
                cmd2.CommandType = CommandType.Text;
                SqlDataReader dr = cmd2.ExecuteReader();

                while (dr.Read())
                {
                    quantifier = dr[0].ToString();

                }
            }


            qty1 = Convert.ToDouble(quantifier) * Convert.ToDouble(textBox1.Text);



            row.Cells["Column1"].Value = txtInvNo.Text;
            row.Cells["Column2"].Value = cboProductList.Text;
            row.Cells["Column4"].Value = qty1;
            row.Cells["Column5"].Value = txtUnitPrice.Text;
            row.Cells["Column6"].Value = txtTPrice.Text;
            row.Cells["Column7"].Value = dtpDatePurchased.Value.ToShortDateString();
            row.Cells["Column8"].Value = cboSupplier.SelectedValue;
            row.Cells["Column9"].Value = cboProductList.EditValue;
            //row.Cells["Column3"].Value = cbosubcat.SelectedValue;
            row.Cells["Column10"].Value = cboQuantifier.SelectedValue;


            sum += Convert.ToDouble(row.Cells["Column6"].Value);

            txtTotals.Text = sum.ToString();




            /////remove blank rows

            bool blank = true;
            foreach (DataGridViewRow _row in dataGridView1.Rows)
            {
                blank = true;
                for (int i = 0; i <= _row.Cells.Count - 1; i++)
                {
                    if (_row.Cells[i].Value != null && !string.IsNullOrEmpty(_row.Cells[i].Value.ToString()))
                    {
                        blank = false;
                        break;
                    }
                }
                if (blank)
                {
                    if (!_row.IsNewRow)
                    {
                        dataGridView1.Rows.Remove(_row);
                    }
                }
            }

            clear();
        }

        private void clear()
        {
            try
            {
                ID = "0";
                cboProductList.Text = "";                
                cboSupplier.Text = "";
                txtInvNo.Text = "";
                txtUnitPrice.Text = "";
                textBox1.Text = "";
                txtTPrice.Text = "";               
                //cboQuantifier.Text = "";
                cboSupplier.SelectedIndex = -1;
                //cboQuantifier.SelectedIndex = -1;
                LoadComboQuantifier();
                chkInvNo.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {


                if (!string.IsNullOrEmpty(txtUnitPrice.Text) && !string.IsNullOrEmpty(textBox1.Text))
                {
                    decimal totaprice = 0;
                    totaprice = Convert.ToDecimal(textBox1.Text) * Convert.ToDecimal(txtUnitPrice.Text);
                    txtTPrice.Text = totaprice.ToString();
                }
                else
                {
                    txtTPrice.Text = "";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                txtUnitPrice.Text = "";
            }
        }

        private void txtUnitPrice_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUnitPrice.Text) && !string.IsNullOrEmpty(textBox1.Text))
                {
                    decimal totaprice = 0;
                    totaprice = Convert.ToDecimal(textBox1.Text) * Convert.ToDecimal(txtUnitPrice.Text);
                    txtTPrice.Text = totaprice.ToString();
                }
                else
                {
                    txtTPrice.Text = "";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                txtUnitPrice.Text = "";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double sum = 0;
                foreach (DataGridViewRow item in this.dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.RemoveAt(item.Index);
                }

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    sum += Convert.ToDouble(dataGridView1.Rows[i].Cells[4].Value);
                }

                txtTotals.Text = sum.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime PurchaseDate;

                if (dataGridView1.Rows.Count > 0)
                {
                    foreach (DataGridViewRow rows in dataGridView1.Rows)
                    {

                        string quantity = "";
                        double qty = 0;

                        using (SqlConnection conn1 = Program.conn())
                        {
                            SqlCommand cmd2 = new SqlCommand("select QuantityAvailable  from ProductList where ID='" + rows.Cells[dataGridView1.Columns["Column9"].Index].Value + "'", conn1);
                            cmd2.CommandType = CommandType.Text;
                            SqlDataReader dr = cmd2.ExecuteReader();

                            while (dr.Read())
                            {
                                quantity = dr[0].ToString();

                            }
                        }

                        PurchaseDate = Convert.ToDateTime(rows.Cells["Column7"].Value);
                        if (ID == "0")
                        {
                            string descr = "Normal Purchase";
                            using (SqlConnection conn2 = Program.conn())
                            {
                                SqlCommand cmd = new SqlCommand("Insert into purchases(InvoiceNo,Quantity,SupplierID,UnitBuyingPrice,TotalBuyingPrice,ProductID,SubProductID,DoneBy,ModifiedBy,DateDone,PurchaseDate,Quantifier,Description) values( '" + rows.Cells["Column1"].Value + "', '" + rows.Cells["Column4"].Value + "','" + rows.Cells["Column8"].Value + "','" + rows.Cells["Column5"].Value + "','" + rows.Cells["Column6"].Value + "','" + rows.Cells["Column9"].Value + "','" + rows.Cells["Column3"].Value + "','" + Program.username + "','" + Program.username + "','" + TodayDate.ToString("yyyy/MM/dd HH:mm:ss") + "', '" + PurchaseDate.ToString("yyyy/MM/dd") + "','" + rows.Cells["Column10"].Value + "', '" + descr + "')", conn2);
                                cmd.CommandType = CommandType.Text;
                                cmd.ExecuteNonQuery();
                            }


                            qty = (Convert.ToDouble(quantity) + Convert.ToDouble(rows.Cells["Column4"].Value));

                            using (SqlConnection conn3 = Program.conn())
                            {
                                SqlCommand cmd1 = new SqlCommand("update ProductList set QuantityAvailable='" + qty + "',ModifiedBy='" + Program.username + "' where ID=" + rows.Cells[dataGridView1.Columns["Column9"].Index].Value + "", conn3);
                                cmd1.CommandType = CommandType.Text;
                                cmd1.ExecuteNonQuery();
                            }

                            //LoadList();
                            //LoadList1();
                            ID = "0";

                        }
                        else
                        {

                            using (SqlConnection conn4 = Program.conn())
                            {
                                SqlCommand cmd = new SqlCommand("update purchases set InvoiceNo='" + rows.Cells["Column1"].Value + "',SupplierID='" + rows.Cells["Column8"].Value + "',UnitBuyingPrice='" + rows.Cells["Column5"].Value + "',ProductID='" + rows.Cells["Column9"].Value + "', SubProductID='" + rows.Cells["Column3"].Value + "',TotalBuyingPrice='" + rows.Cells["Column6"].Value + "',ModifiedBy='" + Program.username + "',PurchaseDate='" + rows.Cells["Column7"].Value + "', Quantifier='" + rows.Cells["Column10"].Value + "' where ID=" + ID + "", conn4);
                                cmd.CommandType = CommandType.Text;
                                cmd.ExecuteNonQuery();
                            }

                            //LoadProducts();
                            //LoadList1();

                            qty = (Convert.ToDouble(quantity) + Convert.ToDouble(rows.Cells["Column4"].Value));

                            using (SqlConnection conn5 = Program.conn())
                            {
                                SqlCommand cmd1 = new SqlCommand("update ProductList set QuantityAvailable='" + qty + "',ModifiedBy='" + Program.username + "' where ID=" + rows.Cells[dataGridView1.Columns["Column9"].Index].Value + "", conn5);
                                cmd1.CommandType = CommandType.Text;
                                cmd1.ExecuteNonQuery();
                            }

                            ID = "0";
                        }
                    }

                }
                clear();
                txtTotals.Text = "";
                dataGridView1.Rows.Clear();
                dataGridView1.Refresh();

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

        private void btnNewSupplier_Click(object sender, EventArgs e)
        {
            Suppliers frm = new Suppliers();
            frm.BackColor = Color.FromArgb(0, 192, 192);
            frm.ShowDialog();
            LoadComboSupp();
        }

        private void chkInvNo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkInvNo.Checked == true)
            {
                using (SqlConnection conn027 = Program.conn())
                {
                    SqlCommand cmd4 = new SqlCommand("AutoGenerateNO", conn027);
                    cmd4.CommandType = CommandType.StoredProcedure;
                    SqlParameter retval = cmd4.Parameters.Add("@NOs", SqlDbType.VarChar, 100);
                    retval.Direction = ParameterDirection.Output;
                    cmd4.ExecuteNonQuery();

                    txtInvNo.Text = retval.Value.ToString();
                }

            }
            else
            {
                txtInvNo.Text = "";
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            string CatName = "";
            string SubCatName = "";
            string ProductDesc = "";
            string ReOrderLevel = "";
            string DoneBy = "";
            string RecNo = "";
            string SNO = "";
            string SP = "";
            string WP = "";
            string VAT = "";




            if (string.IsNullOrEmpty(txtProdDescr.Text))
            {
                MessageBox.Show("Select Description");
                return;
            }
            if (string.IsNullOrEmpty(txtDesc.Text))
            {
                MessageBox.Show("Enter Menu Description");
                return;
            }
            if (string.IsNullOrEmpty(cboQoM.Text))
            {
                MessageBox.Show("Enter Quantity of Measure");
                return;
            }
            if (string.IsNullOrEmpty(txtSP.Text))
            {
                MessageBox.Show("Enter Selling Price");
                return;
            }
            if (string.IsNullOrEmpty(txtwholesale.Text))
            {
                MessageBox.Show("Enter wholesale Price");
                return;
            }
            if (string.IsNullOrEmpty(txtSerialNo.Text))
            {
                MessageBox.Show("Enter Serial Number");
                return;
            }
            if (string.IsNullOrEmpty(txtVat.Text))
            {
                MessageBox.Show("Enter VAT Value");
                return;
            }

            if (ProductID == "0")
            {
                using (SqlConnection conn01 = Program.conn())
                {
                    SqlCommand cmd4 = new SqlCommand("select * from ProductList where ProductDesc='" + txtProdDescr.Text.Replace("'", @"") + "'", conn01);
                    cmd4.CommandType = CommandType.Text;
                    SqlDataReader dr4 = cmd4.ExecuteReader();
                    if (dr4.HasRows)
                    {
                        MessageBox.Show("The Description of the product name already Exists", "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                }
            }

            if (MenuID == "0")
            {
                using (SqlConnection conn07 = Program.conn())
                {
                    SqlCommand cmd4 = new SqlCommand("select * from MenuItems where Description='" + txtDesc.Text.Replace("'", @"") + "'", conn07);
                    cmd4.CommandType = CommandType.Text;
                    SqlDataReader dr4 = cmd4.ExecuteReader();
                    if (dr4.HasRows)
                    {
                        MessageBox.Show("The Description of the menu item Exists for another product");
                        return;
                    }
                }


                using (SqlConnection conn08 = Program.conn())
                {
                    SqlCommand cmd3 = new SqlCommand("select Description from MenuItems where SNo='" + txtSerialNo.Text + "'", conn08);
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
                }

            }



            if (ProductID == "0")
            {

                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("Insert into ProductList(ProductID,ProductSubCategoryID,ProductDesc,DoneBy,ModifiedBy,DateDone,IsVariant, IsActive) values( '" + cboProductCategory.SelectedValue + "', '" + cboSubCategory.SelectedValue + "','" + txtProdDescr.Text.Replace("'", @"") + "', '" + Program.username + "','" + Program.username + "','" + TodayDate.ToString("yyyy/MM/dd HH:mm:ss") + "', '" + chkVariations.Checked + "', '" + chkIsActive.Checked + "')", conn02);
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("The product was saved successfully", "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


                using (SqlConnection conn0111 = Program.conn())
                {
                    SqlCommand cmd444 = new SqlCommand("select ID from ProductList where ProductDesc='" + txtProdDescr.Text.Replace("'", @"") + "'", conn0111);
                    cmd444.CommandType = CommandType.Text;
                    SqlDataReader dr444 = cmd444.ExecuteReader();
                    if (dr444.HasRows)
                    {
                        while (dr444.Read())
                        {
                            ProductIDToSaveInMenu = dr444[0].ToString();
                        }
                    }

                }
            }
            else
            {
                using (SqlConnection conn03 = Program.conn())
                {

                    SqlCommand cmd10 = new SqlCommand("SELECT dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName, dbo.ProductList.ProductDesc, dbo.ProductList.ReOrderLevel, dbo.ProductList.DoneBy, dbo.MenuItems.SP, dbo.MenuItems.WP, dbo.MenuItems.VAT, dbo.MenuItems.QuantityMeasure, " +
                    "dbo.MenuItems.SNo FROM   dbo.ProductCategory INNER JOIN dbo.ProductSubCategory ON dbo.ProductCategory.ID = dbo.ProductSubCategory.CategoryID INNER JOIN  dbo.ProductList ON dbo.ProductCategory.ID = dbo.ProductList.ProductID AND dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID INNER JOIN " +
                    "dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID AND dbo.ProductList.ID = dbo.MenuItems.ProductListID where dbo.ProductList.ID = " + ProductID + "", conn03);
                    cmd10.CommandType = CommandType.Text;
                    SqlDataReader dr10 = cmd10.ExecuteReader();
                    while (dr10.Read())
                    {
                        CatName = dr10[0].ToString();
                        SubCatName = dr10[1].ToString();
                        ProductDesc = dr10[2].ToString();
                        ReOrderLevel = dr10[3].ToString();
                        DoneBy = dr10[4].ToString();
                        SNO = dr10[9].ToString();
                        SP = dr10[5].ToString();
                        WP = dr10[6].ToString();
                        VAT = dr10[7].ToString();
                    }
                }

                using (SqlConnection conn04 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("update ProductList set ProductID='" + cboProductCategory.SelectedValue + "', ProductSubCategoryID='" + cboSubCategory.SelectedValue + "',ProductDesc='" + txtProdDescr.Text.Replace("'", @"") + "',ModifiedBy='" + Program.username + "', IsVariant='" + chkVariations.Checked + "', IsActive='" + chkIsActive.Checked + "' where ID=" + ProductID + "", conn04);
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("The product was Updated successfully", "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSave.Text = "Save";
                }



                string descr = "";
                using (SqlConnection conn05 = Program.conn())
                {
                    descr = "Product SetUp: Product details were changed from:  CatNameFrom- " + CatName + ", SubCatNameFrom- " + SubCatName + ", ProductDescFrom- " + ProductDesc + ", ReOrderLevelFrom- " + ReOrderLevel + ", DoneByFrom- " + DoneBy + ", SellingPriceFrom- " + SP + " , WholesalePriceFrom- " + WP + " , VATFrom- " + VAT + ", SNOFrom- " + SNO + ":  Then To: CatNameTo- " + cboProductCategory.Text + ", SubCatNameTo- " + cboSubCategory.Text + ", ProductDescTo- " + txtProdDescr.Text + ", DoneByTo- " + Program.username + ", SellingPriceTo- " + txtSP.Text + ",  WholesalePriceTo- " + txtwholesale.Text + ",  VATTo- " + txtVat.Text + ",  SNOTo- " + txtSerialNo.Text + "";
                    SqlCommand cmd11 = new SqlCommand("Insert into ActivityLog(Description,DateDone,DoneBy) values('" + descr + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "', '" + Program.username + "')", conn05);
                    cmd11.CommandType = CommandType.Text;
                    cmd11.ExecuteNonQuery();
                }
            }


            if (ProductIDToSaveInMenu != "0")
            {
                if (MenuID == "0")
                {
                    using (SqlConnection conn09 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("Insert into MenuItems(ProductListID,Description,QuantityMeasure,SP,SNo,IsActive,IsMainProduct,wp,DoneBy,DateDone,VAT) values( '" + ProductIDToSaveInMenu + "', '" + txtDesc.Text.Replace("'", @"") + "','" + cboQoM.SelectedValue + "', '" + txtSP.Text + "', '" + txtSerialNo.Text + "', '" + chkIsActive.Checked + "', '" + true + "', '" + txtwholesale.Text + "', '" + Program.username + "', '" + TodayDate.ToString("yyyy/MM/dd HH:mm:ss") + "', '" + txtVat.Text + "')", conn09);
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            if (MenuID != "0")
            {
                string RecNo1 = "";
                using (SqlConnection conn88 = Program.conn())
                {
                    SqlCommand cmd3 = new SqlCommand("select Description from MenuItems where SNo='" + txtSerialNo.Text + "' and ID != '" + MenuID + "'", conn88);
                    cmd3.CommandType = CommandType.Text;
                    SqlDataReader dr3 = cmd3.ExecuteReader();
                    if (dr3.HasRows)
                    {
                        while (dr3.Read())
                        {
                            RecNo1 = dr3[0].ToString();
                        }
                        MessageBox.Show("The Serial Number Exists for " + RecNo1 + " product");
                        return;
                    }
                }


                using (SqlConnection conn002 = Program.conn())
                {
                    SqlCommand cmd5 = new SqlCommand("[UpdateProductDetails]", conn002);
                    cmd5.CommandType = CommandType.StoredProcedure;
                    cmd5.Parameters.AddWithValue("@ID", MenuID);
                    cmd5.Parameters.AddWithValue("@ProductListID", ProductID);
                    cmd5.Parameters.AddWithValue("@Description", txtDesc.Text);
                    cmd5.Parameters.AddWithValue("@QuantityMeasure", cboQoM.SelectedValue);
                    cmd5.Parameters.AddWithValue("@SP", txtSP.Text);
                    cmd5.Parameters.AddWithValue("@SNo", txtSerialNo.Text);
                    cmd5.Parameters.AddWithValue("@IsActive", chkIsActive.Checked);
                    cmd5.Parameters.AddWithValue("@wp", txtwholesale.Text);
                    cmd5.Parameters.AddWithValue("@UserName", Program.username);
                    cmd5.Parameters.AddWithValue("@VAT", txtVat.Text);
                    cmd5.ExecuteNonQuery();
                }
            }

            //save prices

            //check if productID and MenuID exists

            using (SqlConnection connprices= Program.conn())
            {
                string PID="";
                string MID="";
                decimal RetailPrice=0;
                decimal WholesalePrice=0;

                //get productID
                using (SqlConnection conn000000 = Program.conn())
                {
                    SqlCommand cmd44444 = new SqlCommand("select ID from ProductList where ProductDesc='" + txtProdDescr.Text.Replace("'", @"") + "'", conn000000);
                    cmd44444.CommandType = CommandType.Text;
                    SqlDataReader dr44444 = cmd44444.ExecuteReader();
                    if (dr44444.HasRows)
                    {
                        while (dr44444.Read())
                        {
                            PID = dr44444[0].ToString();
                        }
                    }

                }
                //get MenuID
                using (SqlConnection conn8888888 = Program.conn())
                {
                    SqlCommand cmd333333 = new SqlCommand("select ID from MenuItems where SNo='" + txtSerialNo.Text + "'", conn8888888);
                    cmd333333.CommandType = CommandType.Text;
                    SqlDataReader dr333333 = cmd333333.ExecuteReader();
                    if (dr333333.HasRows)
                    {
                        while (dr333333.Read())
                        {
                            MID = dr333333[0].ToString();
                        }
                    }
                }


                SqlCommand cmdCheckPriceExists = new SqlCommand("select RetailPrice,WholesalePrice from ProductPrice where ProductID='" + ProductID  + "' and MenuID='" + MenuID + "' and periodto is null", connprices);
                cmdCheckPriceExists.CommandType = CommandType.Text;
                SqlDataReader CheckPriceExistDataReader = cmdCheckPriceExists.ExecuteReader();
                if (CheckPriceExistDataReader.HasRows)
                {
                    //check if the edited price has changed

                    while (CheckPriceExistDataReader.Read())
                    {
                        decimal g,h;
                        string i, j;
                        g = Convert.ToDecimal(txtwholesale.Text);
                        h = Convert.ToDecimal(txtSP.Text);
                        i = g.ToString("0.0000");
                        j = h.ToString("0.0000");

                        g = Convert.ToDecimal(i);
                        h = Convert.ToDecimal(j);

                        RetailPrice = Convert.ToDecimal(CheckPriceExistDataReader[0].ToString());                        
                        WholesalePrice = Convert.ToDecimal(CheckPriceExistDataReader[1].ToString());                        
                    
                        if (RetailPrice!= h ||  WholesalePrice!= g)
                        {
                            using (SqlConnection updatePrice = Program.conn())
                            {
                                SqlCommand cmdUpdatePrice = new SqlCommand("update ProductPrice set [PeriodTo]='" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "' where  ProductID='" + ProductID + "' and MenuID='" + MenuID + "' and periodto is null", updatePrice);
                                cmdUpdatePrice.CommandType = CommandType.Text;
                                cmdUpdatePrice.ExecuteNonQuery();
                            }

                            using (SqlConnection PriceInsert = Program.conn())
                            {
                                SqlCommand cmdInsertPrice = new SqlCommand("insert into ProductPrice(ProductID, MenuID, RetailPrice, WholesalePrice, DoneBy) values('" + PID + "', '" + MID + "', '" + txtSP.Text + "', '" + txtwholesale.Text + "', '" + Program.username + "')", PriceInsert);
                                cmdInsertPrice.CommandType = CommandType.Text;
                                cmdInsertPrice.ExecuteNonQuery();
                            }

                            
                        }
                    }
                    
                }
                else
                {                  
                   using (SqlConnection connInsertPrice = Program.conn())
                    {
                        SqlCommand cmdInsertPrice = new SqlCommand("insert into ProductPrice(ProductID,MenuID,RetailPrice,WholesalePrice,DoneBy) values('" + PID + "','" + MID + "', '" + txtSP.Text + "', '" + txtwholesale.Text + "',  '" + Program.username + "')", connInsertPrice);
                        cmdInsertPrice.CommandType = CommandType.Text;
                        cmdInsertPrice.ExecuteNonQuery();
                    }
                }
            }



            cboProductCategory.SelectedIndex = -1;
            cboSubCategory.SelectedIndex = -1;

            LoadList();
            loadMenuProducts();
            loadMenuPList();
            LoadProducts();

            ProductID = "0";
            ProductIDToSaveInMenu = "0";
            MenuID = "0";           
            txtProdDescr.Text = "";
            txtSerialNo.Text = "";
            txtDescr.Text = "";
            txtSP.Text = "";
            txtwholesale.Text = "0";
            txtVat.Text = "0";
            //cboProductList.Text = "";
            //cboQoM.SelectedIndex = -1;
            LoadQuantifiersCombo();
            chkVariations.Checked = false;
            checkBox3.Checked = false;
        }

        private void btnclear_Click_1(object sender, EventArgs e)
        {
            Clear();
            LoadList();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            loadlistwithtxt1();
        }

        private void loadlistwithtxt1()
        {
            DateTime fff;
            try
            {
                lstProductList.Items.Clear();

                using (SqlConnection conn06 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand(
                     "SELECT dbo.ProductList.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName, " +
                    "dbo.ProductList.ProductDesc, dbo.ProductList.ReOrderLevel, dbo.MenuItems.ID AS MenuID, dbo.MenuItems.Description, " +
                    "dbo.Quatifiers.Descr, dbo.MenuItems.SP, dbo.MenuItems.SNo, dbo.MenuItems.IsActive, dbo.MenuItems.WP, dbo.MenuItems.IsActive AS Expr1, " +
                    "dbo.ProductList.IsVariant, dbo.MenuItems.VAT FROM   dbo.ProductList INNER JOIN " +
                    "dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID AND dbo.ProductList.ID = dbo.MenuItems.ProductListID AND " +
                    "dbo.ProductList.ProductDesc = dbo.MenuItems.Description INNER JOIN " +
                    "dbo.Quatifiers ON dbo.MenuItems.QuantityMeasure = dbo.Quatifiers.ID LEFT OUTER JOIN " +
                    "dbo.ProductCategory ON dbo.ProductList.ProductID = dbo.ProductCategory.ID LEFT OUTER JOIN " +
                    "dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID " +
                    "WHERE dbo.ProductList.ProductDesc LIKE '%" + txtsearch.Text + "%' ORDER BY dbo.ProductList.ProductDesc"
                    , conn06);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["CategoryName"].ToString());
                        lvi.SubItems.Add(rdr["SubCatName"].ToString());
                        lvi.SubItems.Add(rdr["ReOrderLevel"].ToString());
                        lvi.SubItems.Add(rdr["MenuID"].ToString());
                        lvi.SubItems.Add(rdr["Description"].ToString());
                        lvi.SubItems.Add(rdr["SP"].ToString());
                        lvi.SubItems.Add(rdr["SNo"].ToString());
                        lvi.SubItems.Add(rdr["wp"].ToString());
                        lvi.SubItems.Add(rdr["Descr"].ToString());
                        lvi.SubItems.Add(rdr["IsActive"].ToString());
                        lvi.SubItems.Add(rdr["IsVariant"].ToString());
                        lvi.SubItems.Add(rdr["VAT"].ToString());
                        lstProductList.Items.Add(lvi);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnAddQuantifier_Click(object sender, EventArgs e)
        {
            ProductCategory frm = new ProductCategory();
            frm.BackColor = Color.FromArgb(0, 192, 192);
            frm.ShowDialog();
            loadCategories();

        }

        private void btnAddSubCategory_Click(object sender, EventArgs e)
        {
            ProductCategory frm = new ProductCategory();
            frm.BackColor = Color.FromArgb(0, 192, 192);
            frm.ShowDialog();
            loadCategories();
        }

        private void lstQoM_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void cboProductList_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void txtMenuQoM_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void txtInvNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpDatePurchased_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtTPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboQuantifier_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }
    }
    
}
