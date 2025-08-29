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
    public partial class Purchases : Form
    {
        string ID = "0";
        public Purchases()
        {
            InitializeComponent();
        }

        private void Purchases_Load(object sender, EventArgs e)
        {
            LoadList();
            LoadComboSupp();
            LoadComboCat();
            LoadComboQuantifier();
        }

        private void LoadComboSupp()
        {
            try
            {
                string query = "select FullNames, ID from Suppliers";
                SqlDataAdapter da = new SqlDataAdapter(query, Program.conn());
                DataSet ds = new DataSet();
                da.Fill(ds, "Supplier");
                cboSupplier.DisplayMember = "FullNames";
                cboSupplier.ValueMember = "ID";
                cboSupplier.DataSource = ds.Tables["Supplier"];
                cboSupplier.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }
        private void LoadComboQuantifier()
        {
            try
            {
                string query = "select Descr, ID from Quatifiers";
                SqlDataAdapter da = new SqlDataAdapter(query, Program.conn());
                DataSet ds = new DataSet();
                da.Fill(ds, "Quantifier");
                cboSupplier.DisplayMember = "Descr";
                cboSupplier.ValueMember = "ID";
                cboSupplier.DataSource = ds.Tables["Quantifier"];
                cboSupplier.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void LoadComboCat()
        {
            try
            {
                string query = "select CategoryName, ID from ProductCategory";
                SqlDataAdapter da = new SqlDataAdapter(query, Program.conn());
                DataSet ds = new DataSet();
                da.Fill(ds, "Category");
                cbocat.DisplayMember = "CategoryName";
                cbocat.ValueMember = "ID";
                cbocat.DataSource = ds.Tables["Category"];
                cbocat.SelectedIndex = -1;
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

        private void cbocat_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSubCategory();
           
        }

        private void LoadSubCategory()
        {
            try
            {
                string query = "SELECT dbo.ProductSubCategory.SubCatName,dbo.ProductSubCategory.ID" +
                                            " FROM dbo.ProductSubCategory where dbo.ProductSubCategory.CategoryID='" + cbocat.SelectedValue + "'";
                SqlDataAdapter da = new SqlDataAdapter(query, Program.conn());
                DataSet ds = new DataSet();
                da.Fill(ds, "Category");
                cbosubcat.DisplayMember = "SubCatName";
                cbosubcat.ValueMember = "ID";
                cbosubcat.DataSource = ds.Tables["Category"];
                cbosubcat.SelectedIndex = -1;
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
                string query = "SELECT dbo.ProductList.ID, dbo.ProductList.ProductDesc FROM dbo.ProductList INNER JOIN " +
                           "dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID where dbo.ProductSubCategory.ID='" + cbosubcat.SelectedValue + "'";
                SqlDataAdapter da = new SqlDataAdapter(query, Program.conn());
                DataSet ds = new DataSet();
                da.Fill(ds, "Product");
                cboProduct.DisplayMember = "ProductDesc";
                cboProduct.ValueMember = "ID";
                cboProduct.DataSource = ds.Tables["Product"];
                cboProduct.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void cbosubcat_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadList()
        {
            try
            {
                lstPurchases.Items.Clear();
                SqlCommand cmd = new SqlCommand("SELECT dbo.Purchases.ID, dbo.Purchases.InvoiceNo, dbo.ProductList.ProductID, dbo.ProductSubCategory.SubCatName, dbo.ProductList.ProductDesc, "+
"dbo.Purchases.Quantity, dbo.Suppliers.FullNames, dbo.Purchases.UnitBuyingPrice, dbo.Purchases.TotalBuyingPrice, dbo.Purchases.DestroyedQuantity, "+
"dbo.Purchases.PurchaseDate FROM dbo.Purchases INNER JOIN dbo.ProductSubCategory ON dbo.Purchases.SubProductID = dbo.ProductSubCategory.ID INNER JOIN "+
"dbo.ProductList ON dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID AND dbo.Purchases.ProductID = dbo.ProductList.ID INNER JOIN "+
"dbo.Suppliers ON dbo.Purchases.SupplierID = dbo.Suppliers.ID", Program.conn());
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
                    lvi.SubItems.Add(rdr["PurchaseDate"].ToString());
                    lstPurchases.Items.Add(lvi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }
       

       private void LoadListSearch()
        {
            try
            {
                lstPurchases.Items.Clear();
                SqlCommand cmd = new SqlCommand("SELECT dbo.Purchases.ID, dbo.Purchases.InvoiceNo, dbo.ProductList.ProductID, dbo.ProductSubCategory.SubCatName, dbo.ProductList.ProductDesc, " +
"dbo.Purchases.Quantity, dbo.Suppliers.FullNames, dbo.Purchases.UnitBuyingPrice, dbo.Purchases.TotalBuyingPrice, dbo.Purchases.DestroyedQuantity, " +
"dbo.Purchases.PurchaseDate FROM dbo.Purchases INNER JOIN dbo.ProductSubCategory ON dbo.Purchases.SubProductID = dbo.ProductSubCategory.ID INNER JOIN " +
"dbo.ProductList ON dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID AND dbo.Purchases.ProductID = dbo.ProductList.ID INNER JOIN " +
"dbo.Suppliers ON dbo.Purchases.SupplierID = dbo.Suppliers.ID where (dbo.Purchases.PurchaseDate BETWEEN '" + dtDateFrom.Value + "' AND '" + dtDateTo.Value + "')", Program.conn());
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
                    lvi.SubItems.Add(rdr["PurchaseDate"].ToString());
                    lstPurchases.Items.Add(lvi);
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
                cbocat.Text = "";
                cboProduct.Text = "";
                cbosubcat.Text = "";
                cboSupplier.Text = "";
                txtInvNo.Text = "";               
                txtUnitPrice.Text = "";
                txtQuantity.Text = "";
                txtTPrice.Text = "";
                txtQuantity.Text = "";
                cboSupplier.SelectedIndex = -1;
                cboProduct.SelectedIndex = -1;
                cbosubcat.SelectedIndex = -1;
                cbocat.SelectedIndex = -1;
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string quantity = "";
                double qty = 0;
                if (string.IsNullOrEmpty(cbocat.Text))
                {
                    MessageBox.Show("Select Category");
                    return;
                }
                if (string.IsNullOrEmpty(cboSupplier.Text))
                {
                    MessageBox.Show("Select Supplier");
                    return;
                }
                if (string.IsNullOrEmpty(cboProduct.Text))
                {
                    MessageBox.Show("Select Product");
                    return;
                }

                if (string.IsNullOrEmpty(cbosubcat.Text))
                {
                    MessageBox.Show("Set Sub Category");
                    return;
                }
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


                SqlCommand cmd2 = new SqlCommand("select QuantityAvailable  from ProductList where ID='" + cboProduct.SelectedValue + "'", Program.conn());
                cmd2.CommandType = CommandType.Text;
                SqlDataReader dr = cmd2.ExecuteReader();

                while (dr.Read())
                {
                    quantity = dr[0].ToString();

                }



                if (ID == "0")
                {
                    SqlCommand cmd = new SqlCommand("Insert into purchases(InvoiceNo,Quantity,SupplierID,UnitBuyingPrice,TotalBuyingPrice,ProductID,SubProductID,DoneBy,ModifiedBy,DateDone,PurchaseDate) values( '" + txtInvNo.Text + "', '" + txtQuantity.Text + "','" + cboSupplier.SelectedValue + "','" + txtUnitPrice.Text + "','" + txtTPrice.Text + "','" + cboProduct.SelectedValue + "','" + cbosubcat.SelectedValue + "','" + Program.username + "','" + Program.username + "','" + DateTime.UtcNow + "', '" + dtpDatePurchased.Value.ToString("M-dd-yyyy") + "')", Program.conn());
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();

                    qty = (Convert.ToDouble(quantity) + Convert.ToDouble(txtQuantity.Text));
                    SqlCommand cmd1 = new SqlCommand("update ProductList set QuantityAvailable='" + qty + "',ModifiedBy='" + Program.username + "' where ID=" + cboProduct.SelectedValue + "", Program.conn());
                    cmd1.CommandType = CommandType.Text;
                    cmd1.ExecuteNonQuery();

                    LoadList();
                    clear();
                    ID = "0";

                }
                else
                {
                    SqlCommand cmd = new SqlCommand("update purchases set InvoiceNo='" + txtInvNo.Text + "',SupplierID='" + cboSupplier.SelectedValue + "',UnitBuyingPrice='" + txtUnitPrice.Text + "',ProductID='" + cboProduct.SelectedValue + "', SubProductID='" + cbosubcat.SelectedValue + "',TotalBuyingPrice='" + txtTPrice.Text + "',ModifiedBy='" + Program.username + "',PurchaseDate='" + dtpDatePurchased.Value.Date + "' where ID=" + ID + "", Program.conn());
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

        private void lstPurchases_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        private void lstPurchases_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstPurchases.Items.Count > 0)
                {
                    ID = lstPurchases.SelectedItems[0].SubItems[0].Text;
                    txtInvNo.Text = lstPurchases.SelectedItems[0].SubItems[1].Text;
                    cbocat.SelectedValue = lstPurchases.SelectedItems[0].SubItems[2].Text;
                    cbosubcat.Text = lstPurchases.SelectedItems[0].SubItems[3].Text;
                    cboProduct.Text = lstPurchases.SelectedItems[0].SubItems[4].Text;
                    txtQuantity.Text = lstPurchases.SelectedItems[0].SubItems[5].Text;
                    cboSupplier.Text = lstPurchases.SelectedItems[0].SubItems[6].Text;
                    txtUnitPrice.Text = lstPurchases.SelectedItems[0].SubItems[7].Text;
                    txtTPrice.Text = lstPurchases.SelectedItems[0].SubItems[8].Text;
                    dtpDatePurchased.Text = lstPurchases.SelectedItems[0].SubItems[10].Text;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
            
        }

        private void lstPurchases_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txtUnitPrice_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if(!string.IsNullOrEmpty(cbocat.Text))
                {
                    if (string.IsNullOrEmpty(txtQuantity.Text))
                    {
                        MessageBox.Show("Enter Quantity");
                        return;
                    }
                }
                
                
                if(!string.IsNullOrEmpty(txtUnitPrice.Text))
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

        private void txtTPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLoadSales_Click(object sender, EventArgs e)
        {
            LoadListSearch();
        }

        private void btnreport_Click(object sender, EventArgs e)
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
        private void PrintDetailed()
        {
            ReportDocument report = new ReportDocument();
            CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

            report.Load(Environment.CurrentDirectory + "\\Reports\\PurchasesReportSummary.rpt");
            report.FileName = Environment.CurrentDirectory + "\\Reports\\PurchasesReportSummary.rpt";

            ConInfo.ConnectionInfo.UserID = Properties.Settings.Default.UserName;
            ConInfo.ConnectionInfo.Password = Properties.Settings.Default.Password;
            ConInfo.ConnectionInfo.ServerName = Properties.Settings.Default.Server;
            ConInfo.ConnectionInfo.DatabaseName = Properties.Settings.Default.Db;



            report.Database.Tables[0].ApplyLogOnInfo(ConInfo);

            report.SetParameterValue("@From", dtDateFrom.Value.ToString("yyyy-MM-dd"));
            report.SetParameterValue("@To", dtDateTo.Value.ToString("yyyy-MM-dd"));

            frmViewer frm = new frmViewer();
            frm.crystalReportViewer1.ReportSource = report;
            frm.ShowDialog();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

    }
}
