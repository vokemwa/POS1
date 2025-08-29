using CrystalDecisions.CrystalReports.Engine;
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
    public partial class frmPurchases : Form
    {
        string ID = "0";
        string ID1 = "0";
        double sum = 0;
        public frmPurchases()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void frmPurchases_Load(object sender, EventArgs e)
        {
            LoadList();
            LoadComboSupp();           
            LoadList1();
            LoadComboSupp1();           
            LoadComboQuantifier();
            LoadComboQuantifierEdit();
            LoadProducts();
            LoadProducts1();
          

        }
        private void LoadComboQuantifier()
        {
            try
            {
                using (SqlConnection conn001 = Program.conn())
                {
                    string query = "select Descr, ID from Quatifiers where isactive=1 order by Descr asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn001);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Quantifier");
                    cboQuantifier.DisplayMember = "Descr";
                    cboQuantifier.ValueMember = "ID";
                    cboQuantifier.DataSource = ds.Tables["Quantifier"];
                    cboQuantifier.SelectedIndex = -1;
                }
                   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void LoadComboQuantifierEdit()
        {
            try
            {
                using (SqlConnection conn002 = Program.conn())
                {
                    string query = "select Descr, ID from Quatifiers order by Descr asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn002);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Quantifier");
                    comboBox5.DisplayMember = "Descr";
                    comboBox5.ValueMember = "ID";
                    comboBox5.DataSource = ds.Tables["Quantifier"];
                    comboBox5.SelectedIndex = -1;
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

        private void LoadComboSupp1()
        {
            try
            {
                using (SqlConnection conn004 = Program.conn())
                {
                    string query = "select FullNames, ID from Suppliers where IsActive=1 order by FullNames asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn004);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Supplier");
                    comboBox4.DisplayMember = "FullNames";
                    comboBox4.ValueMember = "ID";
                    comboBox4.DataSource = ds.Tables["Supplier"];
                    comboBox4.SelectedIndex = -1;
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
                    //cboProductList.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void LoadProducts1()
        {
            try
            {
                using (SqlConnection conn009 = Program.conn())
                {
                    string query = "SELECT dbo.ProductList.ID, dbo.ProductList.ProductDesc FROM dbo.ProductList " +
                           "order by dbo.ProductList.ProductDesc asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn009);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "Product");
                    comboBox2.DisplayMember = "ProductDesc";
                    comboBox2.ValueMember = "ID";
                    comboBox2.DataSource = ds.Tables["Product"];
                    comboBox2.SelectedIndex = -1;
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void LoadList()
        {
            DateTime fff;
            try
            {
                //lstPurchases.Items.Clear();

                using (SqlConnection conn01 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT dbo.Purchases.ID, dbo.Purchases.InvoiceNo, dbo.ProductList.ProductID, dbo.ProductSubCategory.SubCatName, dbo.ProductList.ProductDesc, " +
                "dbo.Purchases.Quantity, dbo.Suppliers.FullNames, dbo.Purchases.UnitBuyingPrice, dbo.Purchases.TotalBuyingPrice, dbo.Purchases.DestroyedQuantity, " +
                "dbo.Purchases.PurchaseDate FROM dbo.Purchases INNER JOIN dbo.ProductSubCategory ON dbo.Purchases.SubProductID = dbo.ProductSubCategory.ID INNER JOIN " +
                "dbo.ProductList ON dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID AND dbo.Purchases.ProductID = dbo.ProductList.ID INNER JOIN " +
                "dbo.Suppliers ON dbo.Purchases.SupplierID = dbo.Suppliers.ID where dbo.Purchases.PurchaseDate='" + DateTime.Today.ToString("yyyy/MM/dd") + "' order by dbo.ProductList.ProductDesc asc", conn01);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["InvoiceNo"].ToString());
                        lvi.SubItems.Add(rdr["ProductID"].ToString());
                        lvi.SubItems.Add(rdr["SubCatName"].ToString());
                        lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["Quantity"].ToString());
                        lvi.SubItems.Add(rdr["FullNames"].ToString());
                        lvi.SubItems.Add(rdr["UnitBuyingPrice"].ToString());
                        lvi.SubItems.Add(rdr["TotalBuyingPrice"].ToString());
                        lvi.SubItems.Add(rdr["DestroyedQuantity"].ToString());
                        fff = Convert.ToDateTime(rdr["PurchaseDate"].ToString());
                        lvi.SubItems.Add(fff.ToShortDateString());
                        //lstPurchases.Items.Add(lvi);
                    }
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void LoadList1()
        {
            DateTime fff;
            try
            {
                listView1.Items.Clear();

                using (SqlConnection conn02 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT dbo.Purchases.ID, dbo.Purchases.InvoiceNo, dbo.ProductList.ProductID, dbo.ProductList.ProductDesc, dbo.Purchases.Quantity, dbo.Suppliers.FullNames, dbo.Purchases.UnitBuyingPrice, dbo.Purchases.TotalBuyingPrice, dbo.Purchases.DestroyedQuantity, " +
                    "dbo.Purchases.PurchaseDate, dbo.Purchases.Quantifier FROM   dbo.Purchases INNER JOIN dbo.ProductList ON dbo.Purchases.ProductID = dbo.ProductList.ID LEFT OUTER JOIN dbo.Suppliers ON dbo.Purchases.SupplierID = dbo.Suppliers.ID where dbo.Purchases.PurchaseDate='" + DateTime.Today.ToString("yyyy/MM/dd") + "' order by dbo.ProductList.ProductDesc", conn02);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["InvoiceNo"].ToString());
                        lvi.SubItems.Add(rdr["ProductID"].ToString());                        
                        lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["Quantity"].ToString());
                        lvi.SubItems.Add(rdr["FullNames"].ToString());
                        lvi.SubItems.Add(rdr["UnitBuyingPrice"].ToString());
                        lvi.SubItems.Add(rdr["TotalBuyingPrice"].ToString());
                        lvi.SubItems.Add(rdr["DestroyedQuantity"].ToString());
                        fff = Convert.ToDateTime(rdr["PurchaseDate"].ToString());
                        lvi.SubItems.Add(fff.ToShortDateString());
                        lvi.SubItems.Add(rdr["Quantifier"].ToString());
                        listView1.Items.Add(lvi);
                    }
                }
                   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void LoadListSearch()
        {
            DateTime fff;
            //try
            //{
            //   // lstPurchases.Items.Clear();

            //    using (SqlConnection conn03 = Program.conn())
            //    {
            //        SqlCommand cmd = new SqlCommand("SELECT dbo.Purchases.ID, dbo.Purchases.InvoiceNo, dbo.ProductList.ProductID, dbo.ProductSubCategory.SubCatName, dbo.ProductList.ProductDesc, " +
            //    "dbo.Purchases.Quantity, dbo.Suppliers.FullNames, dbo.Purchases.UnitBuyingPrice, dbo.Purchases.TotalBuyingPrice, dbo.Purchases.DestroyedQuantity, " +
            //    "dbo.Purchases.PurchaseDate FROM dbo.Purchases INNER JOIN dbo.ProductSubCategory ON dbo.Purchases.SubProductID = dbo.ProductSubCategory.ID INNER JOIN " +
            //    "dbo.ProductList ON dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID AND dbo.Purchases.ProductID = dbo.ProductList.ID INNER JOIN " +
            //    "dbo.Suppliers ON dbo.Purchases.SupplierID = dbo.Suppliers.ID where (dbo.Purchases.PurchaseDate BETWEEN '" + dtDateFrom.Value.ToString("yyyy/MM/dd") + "' AND '" + dtDateTo.Value.ToString("yyyy/MM/dd") + "') order by dbo.ProductList.ProductDesc asc", conn03);
            //        cmd.CommandType = CommandType.Text;
            //        SqlDataReader rdr = null;
            //        rdr = cmd.ExecuteReader();
            //        while (rdr.Read())
            //        {

            //            ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
            //            lvi.SubItems.Add(rdr["InvoiceNo"].ToString());
            //            lvi.SubItems.Add(rdr["ProductID"].ToString());
            //            lvi.SubItems.Add(rdr["SubCatName"].ToString());
            //            lvi.SubItems.Add(rdr["ProductDesc"].ToString());
            //            lvi.SubItems.Add(rdr["Quantity"].ToString());
            //            lvi.SubItems.Add(rdr["FullNames"].ToString());
            //            lvi.SubItems.Add(rdr["UnitBuyingPrice"].ToString());
            //            lvi.SubItems.Add(rdr["TotalBuyingPrice"].ToString());
            //            lvi.SubItems.Add(rdr["DestroyedQuantity"].ToString());
            //            fff = Convert.ToDateTime(rdr["PurchaseDate"].ToString());
            //            lvi.SubItems.Add(fff.ToShortDateString());
            //            //lstPurchases.Items.Add(lvi);
            //        }
            //    }
                    
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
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
                txtQuantity.Text = "";
                txtTPrice.Text = "";
                txtQuantity.Text = "";
                cboQuantifier.Text = "";
                cboSupplier.SelectedIndex = -1;               
                cboQuantifier.SelectedIndex = -1;
                chkInvNo.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

       



        private void lstPurchases_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

     
        private void lstPurchases_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

     

        private void txtTPrice_TextChanged(object sender, EventArgs e)
        {

        }

       
      
        private void PrintDetailed()
        {
            //ReportDocument report = new ReportDocument();
            //CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

            //report.Load(Environment.CurrentDirectory + "\\Reports\\PurchasesReportSummary.rpt");
            //report.FileName = Environment.CurrentDirectory + "\\Reports\\PurchasesReportSummary.rpt";

            //ConInfo.ConnectionInfo.UserID = Properties.Settings.Default.UserName;
            //ConInfo.ConnectionInfo.Password = Properties.Settings.Default.Password;
            //ConInfo.ConnectionInfo.ServerName = Properties.Settings.Default.Server;
            //ConInfo.ConnectionInfo.DatabaseName = Properties.Settings.Default.Db;



            //report.Database.Tables[0].ApplyLogOnInfo(ConInfo);

            //report.SetParameterValue("@From", dtDateFrom.Value.ToString("yyyy-MM-dd"));
            //report.SetParameterValue("@To", dtDateTo.Value.ToString("yyyy-MM-dd"));

            //frmViewer frm = new frmViewer();
            //frm.crystalReportViewer1.ReportSource = report;
            //frm.crystalReportViewer1.Refresh();
            //frm.ShowDialog();
        }

        

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
            //if (string.IsNullOrEmpty(cbocat.Text))
            //{
            //    MessageBox.Show("Select Category");
            //    return;
            //}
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

            //if (string.IsNullOrEmpty(cbosubcat.Text))
            //{
            //    MessageBox.Show("Set Sub Category");
            //    return;
            //}
            if (string.IsNullOrEmpty(txtInvNo.Text))
            {
                MessageBox.Show("Set Invoice Number");
                return;
            }
            if (string.IsNullOrEmpty(txtQuantity.Text))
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
                

            qty1 = Convert.ToDouble(quantifier) * Convert.ToDouble(txtQuantity.Text);



            row.Cells["Column1"].Value = txtInvNo.Text;
            row.Cells["Column2"].Value = cboProductList.Text;
            row.Cells["Column4"].Value = qty1;
            row.Cells["Column5"].Value = txtUnitPrice.Text;
            row.Cells["Column6"].Value = txtTPrice.Text;
            row.Cells["Column7"].Value = dtpDatePurchased.Value.ToString("yyyy/MM/dd");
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

        private void btnclear_Click_1(object sender, EventArgs e)
        {
            clear();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            //this.Close();
            this.Dispose();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            try
            {

                if (dataGridView1.Rows.Count > 0)
                {
                    foreach (DataGridViewRow rows in dataGridView1.Rows)
                    {

                        string quantity = "";
                        double qty = 0;

                        using(SqlConnection conn1= Program.conn())
                        {
                            SqlCommand cmd2 = new SqlCommand("select QuantityAvailable  from ProductList where ID='" + rows.Cells[dataGridView1.Columns["Column9"].Index].Value + "'", conn1);
                            cmd2.CommandType = CommandType.Text;
                            SqlDataReader dr = cmd2.ExecuteReader();

                            while (dr.Read())
                            {
                                quantity = dr[0].ToString();

                            }
                        }
                           

                        if (ID == "0")
                        {
                            string descr = "Normal Purchase";
                            using (SqlConnection conn2 = Program.conn())
                            {
                                SqlCommand cmd = new SqlCommand("Insert into purchases(InvoiceNo,Quantity,SupplierID,UnitBuyingPrice,TotalBuyingPrice,ProductID,SubProductID,DoneBy,ModifiedBy,DateDone,PurchaseDate,Quantifier,Description) values( '" + rows.Cells["Column1"].Value + "', '" + rows.Cells["Column4"].Value + "','" + rows.Cells["Column8"].Value + "','" + rows.Cells["Column5"].Value + "','" + rows.Cells["Column6"].Value + "','" + rows.Cells["Column9"].Value + "','" + rows.Cells["Column3"].Value + "','" + Program.username + "','" + Program.username + "','" + DateTime.Now.ToString("yyyy/MM/dd") + "', '" + rows.Cells["Column7"].Value + "','" + rows.Cells["Column10"].Value + "','" + descr + "')", conn2);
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
                                
                            LoadList();
                            LoadList1();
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
                                
                            LoadList();
                            LoadList1();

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

       

        private void txtUnitPrice_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
              if (!string.IsNullOrEmpty(txtUnitPrice.Text) && !string.IsNullOrEmpty(txtQuantity.Text))
                {                    
                    decimal totaprice = 0;
                    totaprice = Convert.ToDecimal(txtQuantity.Text) * Convert.ToDecimal(txtUnitPrice.Text);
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

        private void btnLoadSales_Click_1(object sender, EventArgs e)
        {
            LoadListSearch();
        }

        private void btnreport_Click_1(object sender, EventArgs e)
        {
            try
            {

                PrintDetailed();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void lstPurchases_SelectedIndexChanged_2(object sender, EventArgs e)
        {

        }
        private void loadlistwithtxt()
        {
            DateTime fff;
            //try
            //{
            //    lstPurchases.Items.Clear();

            //    using (SqlConnection conn05 = Program.conn())
            //    {
            //        SqlCommand cmd = new SqlCommand("SELECT dbo.Purchases.ID, dbo.Purchases.InvoiceNo, dbo.ProductList.ProductID, dbo.ProductSubCategory.SubCatName, dbo.ProductList.ProductDesc, " +
            //    "dbo.Purchases.Quantity, dbo.Suppliers.FullNames, dbo.Purchases.UnitBuyingPrice, dbo.Purchases.TotalBuyingPrice, dbo.Purchases.DestroyedQuantity, " +
            //    "dbo.Purchases.PurchaseDate FROM dbo.Purchases INNER JOIN dbo.ProductSubCategory ON dbo.Purchases.SubProductID = dbo.ProductSubCategory.ID INNER JOIN " +
            //    "dbo.ProductList ON dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID AND dbo.Purchases.ProductID = dbo.ProductList.ID INNER JOIN " +
            //    "dbo.Suppliers ON dbo.Purchases.SupplierID = dbo.Suppliers.ID where (dbo.Purchases.PurchaseDate BETWEEN '" + dtDateFrom.Value + "' AND '" + dtDateTo.Value + "') AND dbo.Purchases.InvoiceNo like '%" + textBox1.Text + "%' order by dbo.ProductList.ProductDesc asc", conn05);
            //        cmd.CommandType = CommandType.Text;
            //        SqlDataReader rdr = null;
            //        rdr = cmd.ExecuteReader();
            //        while (rdr.Read())
            //        {

            //            ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
            //            lvi.SubItems.Add(rdr["InvoiceNo"].ToString());
            //            lvi.SubItems.Add(rdr["ProductID"].ToString());
            //            lvi.SubItems.Add(rdr["SubCatName"].ToString());
            //            lvi.SubItems.Add(rdr["ProductDesc"].ToString());
            //            lvi.SubItems.Add(rdr["Quantity"].ToString());
            //            lvi.SubItems.Add(rdr["FullNames"].ToString());
            //            lvi.SubItems.Add(rdr["UnitBuyingPrice"].ToString());
            //            lvi.SubItems.Add(rdr["TotalBuyingPrice"].ToString());
            //            lvi.SubItems.Add(rdr["DestroyedQuantity"].ToString());
            //            fff = Convert.ToDateTime(rdr["PurchaseDate"].ToString());
            //            lvi.SubItems.Add(fff.ToShortDateString());
            //            lstPurchases.Items.Add(lvi);
            //        }
            //    }
                    
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }

        private void loadlistwithtxt1()
        {
            DateTime fff;
            try
            {
                listView1.Items.Clear();

                using (SqlConnection conn06 = Program.conn())
                {
               SqlCommand cmd = new SqlCommand("SELECT dbo.Purchases.ID, dbo.Purchases.InvoiceNo, dbo.ProductList.ProductID, dbo.ProductSubCategory.SubCatName, dbo.ProductList.ProductDesc, " +
               "dbo.Purchases.Quantity, dbo.Suppliers.FullNames, dbo.Purchases.UnitBuyingPrice, dbo.Purchases.TotalBuyingPrice, dbo.Purchases.DestroyedQuantity, " +
               "dbo.Purchases.PurchaseDate FROM dbo.Purchases INNER JOIN dbo.ProductSubCategory ON dbo.Purchases.SubProductID = dbo.ProductSubCategory.ID INNER JOIN " +
               "dbo.ProductList ON dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID AND dbo.Purchases.ProductID = dbo.ProductList.ID INNER JOIN " +
               "dbo.Suppliers ON dbo.Purchases.SupplierID = dbo.Suppliers.ID where dbo.Purchases.InvoiceNo like '%" + textBox3.Text + "%' order by dbo.ProductList.ProductDesc asc", conn06);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["InvoiceNo"].ToString());
                        lvi.SubItems.Add(rdr["ProductID"].ToString());
                        lvi.SubItems.Add(rdr["SubCatName"].ToString());
                        lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["Quantity"].ToString());
                        lvi.SubItems.Add(rdr["FullNames"].ToString());
                        lvi.SubItems.Add(rdr["UnitBuyingPrice"].ToString());
                        lvi.SubItems.Add(rdr["TotalBuyingPrice"].ToString());
                        lvi.SubItems.Add(rdr["DestroyedQuantity"].ToString());
                        fff = Convert.ToDateTime(rdr["PurchaseDate"].ToString());
                        lvi.SubItems.Add(fff.ToShortDateString());
                        //lvi.SubItems.Add(rdr["PurchaseDate"].ToString());
                        listView1.Items.Add(lvi);
                    }
                }
                   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void lstPurchases_Click_1(object sender, EventArgs e)
        {
           


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            loadlistwithtxt();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
      
            

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {

                if (!string.IsNullOrEmpty(textBox2.Text) && !string.IsNullOrEmpty(textBox4.Text))
                {
                    decimal totaprice = 0;
                    totaprice = Convert.ToDecimal(textBox4.Text) * Convert.ToDecimal(textBox2.Text);
                    textBox5.Text = totaprice.ToString();
                }
                else
                {
                    textBox5.Text = "";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                textBox2.Text = "";
            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
           
        }

        private void listView1_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.Items.Count > 0)
                {
                    string quantifier = "";
                    decimal qty1 = 0;

                    using (SqlConnection conn07 = Program.conn())
                    {
                        SqlCommand cmd2 = new SqlCommand("select quantity  from Quatifiers where ID='" + listView1.SelectedItems[0].SubItems[10].Text + "'", conn07);
                        cmd2.CommandType = CommandType.Text;
                        SqlDataReader dr = cmd2.ExecuteReader();

                        while (dr.Read())
                        {
                            quantifier = dr[0].ToString();

                        }
                    }
                        

                    qty1 = Convert.ToDecimal(listView1.SelectedItems[0].SubItems[4].Text) / Convert.ToDecimal(quantifier);
                    ID1 = listView1.SelectedItems[0].SubItems[0].Text;
                    textBox3.Text = listView1.SelectedItems[0].SubItems[1].Text;                   
                    comboBox2.Text = listView1.SelectedItems[0].SubItems[3].Text;
                    textBox4.Text = qty1.ToString();
                    comboBox4.Text = listView1.SelectedItems[0].SubItems[5].Text;
                    textBox2.Text = listView1.SelectedItems[0].SubItems[6].Text;
                    textBox5.Text = listView1.SelectedItems[0].SubItems[7].Text;
                    dateTimePicker1.Text = listView1.SelectedItems[0].SubItems[9].Text;
                    comboBox5.SelectedValue = listView1.SelectedItems[0].SubItems[10].Text;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            loadlistwithtxt1();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadListSearch1();
        }

        private void LoadListSearch1()
        {
            DateTime fff;
            try
            {
                listView1.Items.Clear();

                using (SqlConnection conn08 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand("SELECT dbo.Purchases.ID, dbo.Purchases.InvoiceNo, dbo.ProductList.ProductID, dbo.ProductList.ProductDesc, dbo.Purchases.Quantity, dbo.Suppliers.FullNames, dbo.Purchases.UnitBuyingPrice, dbo.Purchases.TotalBuyingPrice, dbo.Purchases.DestroyedQuantity, " +
                    "dbo.Purchases.PurchaseDate, dbo.Purchases.Quantifier FROM   dbo.Purchases INNER JOIN dbo.ProductList ON dbo.Purchases.ProductID = dbo.ProductList.ID LEFT OUTER JOIN dbo.Suppliers ON dbo.Purchases.SupplierID = dbo.Suppliers.ID where (dbo.Purchases.PurchaseDate BETWEEN '" + dateTimePicker3.Value.ToString("yyyy/MM/dd") + "' AND '" + dateTimePicker2.Value.ToString("yyyy/MM/dd") + "') order by dbo.ProductList.ProductDesc asc", conn08);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["InvoiceNo"].ToString());
                        lvi.SubItems.Add(rdr["ProductID"].ToString());
                        //lvi.SubItems.Add(rdr["SubCatName"].ToString());
                        lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["Quantity"].ToString());
                        lvi.SubItems.Add(rdr["FullNames"].ToString());
                        lvi.SubItems.Add(rdr["UnitBuyingPrice"].ToString());
                        lvi.SubItems.Add(rdr["TotalBuyingPrice"].ToString());
                        lvi.SubItems.Add(rdr["DestroyedQuantity"].ToString());
                        fff = Convert.ToDateTime(rdr["PurchaseDate"].ToString());
                        lvi.SubItems.Add(fff.ToShortDateString());
                        lvi.SubItems.Add(rdr["Quantifier"].ToString());
                        listView1.Items.Add(lvi);
                    }
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

    

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            try
            {

                
                if (!string.IsNullOrEmpty(txtUnitPrice.Text) && !string.IsNullOrEmpty(txtQuantity.Text))
                {
                    decimal totaprice = 0;
                    totaprice = Convert.ToDecimal(txtQuantity.Text) * Convert.ToDecimal(txtUnitPrice.Text);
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

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        try
            {


                if (!string.IsNullOrEmpty(textBox4.Text) && !string.IsNullOrEmpty(textBox2.Text))
                {
                    decimal totaprice = 0;
                    totaprice = Convert.ToDecimal(textBox4.Text) * Convert.ToDecimal(textBox2.Text);
                    textBox5.Text = totaprice.ToString();
                }
                else
                {
                    textBox5.Text = "";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                textBox4.Text = "";
            }
        }

        private void btnNewSupplier_Click(object sender, EventArgs e)
        {
            Suppliers frm = new Suppliers();
            frm.BackColor = Color.FromArgb(0, 192, 192);
            frm.ShowDialog();
        }
        public void refreshCombo()
        {
            LoadComboSupp();
        }

        private void cboSupplier_MouseClick(object sender, MouseEventArgs e)
        {
            LoadComboSupp();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //this.Close();
            this.Dispose();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //this.Close();
            this.Dispose();
        }

        private void btnEditPurchase_Click(object sender, EventArgs e)
        {
            try
            {
                string InvNo = "";
                string quantity = "";
                decimal qtydiff = 0;
                decimal QuantityAvailable = 0;
                decimal QuantityTotal = 0;
                decimal TotalPrice = 0;
                string descr = "";

                if (ID1 == "0")
                {
                    MessageBox.Show("You cannot enter New purchases here");
                    return;
                }
                else
                {
                    using (SqlConnection conn020 = Program.conn())
                    {
                        SqlCommand cmd2 = new SqlCommand("select InvoiceNo  from purchases where ID='" + ID1 + "'", conn020);
                        cmd2.CommandType = CommandType.Text;
                        SqlDataReader dr = cmd2.ExecuteReader();

                        while (dr.Read())
                        {
                            InvNo = dr[0].ToString();

                        }
                    }
                        

                    if (textBox3.Text != InvNo)
                    {
                        MessageBox.Show("The invoice Number You are entering is different from what is already in the system");
                        return;
                    }

                    using (SqlConnection conn021 = Program.conn())
                    {
                        SqlCommand cmd4 = new SqlCommand("select QuantityAvailable  from ProductList where ID='" + comboBox2.SelectedValue + "'", conn021);
                        cmd4.CommandType = CommandType.Text;
                        SqlDataReader dr4 = cmd4.ExecuteReader();

                        while (dr4.Read())
                        {
                            QuantityAvailable = Convert.ToDecimal(dr4[0].ToString());

                        }
                    }

                    using (SqlConnection conn022 = Program.conn())
                    {
                        SqlCommand cmd = new SqlCommand("select Quantity  from purchases where ID='" + ID1 + "'", conn022);
                        cmd.CommandType = CommandType.Text;
                        SqlDataReader dr1 = cmd.ExecuteReader();

                        while (dr1.Read())
                        {
                            quantity = dr1[0].ToString();

                        }
                    }     
                    string quantifier = "";
                    double qty1 = 0;

                    using (SqlConnection conn023 = Program.conn())
                    {
                        SqlCommand cmd3 = new SqlCommand("select quantity  from Quatifiers where ID='" + comboBox5.SelectedValue + "'", conn023);
                        cmd3.CommandType = CommandType.Text;
                        SqlDataReader dr2 = cmd3.ExecuteReader();

                        while (dr2.Read())
                        {
                            quantifier = dr2[0].ToString();

                        }
                    }
                        

                    qty1 = Convert.ToDouble(quantifier) * Convert.ToDouble(textBox4.Text);


                    
                    qtydiff = Convert.ToDecimal(qty1) + Convert.ToDecimal(txtQsubtract.Text);
                    TotalPrice = qtydiff * Convert.ToDecimal(textBox2.Text);

                    
                    QuantityTotal = QuantityAvailable + Convert.ToDecimal(txtQsubtract.Text);


                    using (SqlConnection conn024 = Program.conn())
                    {
                        SqlCommand cmd7 = new SqlCommand("update purchases set Quantity='" + qtydiff + "', UnitBuyingPrice='" + textBox2.Text + "',TotalBuyingPrice='" + TotalPrice + "',ModifiedBy='" + Program.username + "',PurchaseDate='" + dateTimePicker1.Value.ToString("yyyy/MM/dd") + "' where ID=" + ID1 + "", conn024);
                        cmd7.CommandType = CommandType.Text;
                        cmd7.ExecuteNonQuery();
                    }
                        
                    LoadList1();
                    ID1 = "0";

                    using (SqlConnection conn025 = Program.conn())
                    {
                        SqlCommand cmd8 = new SqlCommand("update ProductList set QuantityAvailable='" + QuantityTotal + "',ModifiedBy='" + Program.username + "' where ID=" + comboBox2.SelectedValue + "", conn025);
                        cmd8.CommandType = CommandType.Text;
                        cmd8.ExecuteNonQuery();
                    }



                   
                    descr = "Purchase Adjustment: "+ comboBox2.Text + " of invoice number "+ textBox3.Text + "  changed Quantity from " + quantity + " to "+ qtydiff + " dated on "+ DateTime.Now.ToString("yyyy/MM/dd") +"";

                    using (SqlConnection conn026 = Program.conn())
                    { 
                        SqlCommand cmd10 = new SqlCommand("Insert into ActivityLog(Description,DateDone,DoneBy) values('" + descr + "', '" + DateTime.Now.ToString("yyyy/MM/dd") + "', '" + Program.username + "')", conn026);
                        cmd10.CommandType = CommandType.Text;
                        cmd10.ExecuteNonQuery();
                    }                  

                    comboBox4.SelectedIndex = -1;
                    comboBox2.SelectedIndex = -1;                   
                    comboBox5.SelectedIndex = -1;
                    textBox3.Text = "";
                    textBox4.Text = "";
                    textBox2.Text = "";
                    textBox5.Text = "";
                    txtQsubtract.Text = "";
                    LoadListSearch1();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());                
            }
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

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

     
    }
}
