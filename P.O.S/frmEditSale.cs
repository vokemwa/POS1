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
    public partial class frmEditSale : Form
    {
        public frmEditSale()
        {
            InitializeComponent();
        }

        private void frmEditSale_Load(object sender, EventArgs e)
        {

            
            
        }

        private void LoadSales()
        {
            var select = "SELECT dbo.Sales.SalesNo as ReceiptNumber, dbo.MenuItems.Description as MenuItemDescription, dbo.ProductList.ProductDesc as ProductDescription, dbo.Sales.QuantitySold as TotalQuantitySold, dbo.Sales.UnitsSold, dbo.Sales.UnitPrice," +
                         "dbo.Sales.TotalPrice, dbo.Sales.TotalAmountPaid, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName, dbo.Sales.SNO, dbo.Sales.PListID, dbo.MenuItems.QuantityMeasure " +
                         "FROM dbo.ProductList INNER JOIN " +
                         "dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID INNER JOIN " +
                         "dbo.Sales ON dbo.MenuItems.ID = dbo.Sales.MenuItemID INNER JOIN " +
                         "dbo.ProductCategory ON dbo.ProductList.ProductID = dbo.ProductCategory.ID INNER JOIN " +
                         "dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID " +
                         "WHERE (dbo.Sales.DateSold BETWEEN '" + dtDateFrom.Value + "' AND '" + dtDateTo.Value + "') AND (dbo.Sales.NotPaidStatus = 0) ORDER BY dbo.Sales.SalesNo asc";

            var dataAdapter = new SqlDataAdapter(select, Program.conn());

            var commandBuilder = new SqlCommandBuilder(dataAdapter);
            var ds = new DataSet();
            dataAdapter.Fill(ds);
            //dataGridView1.ReadOnly = true;            
            dataGridView1.DataSource = ds.Tables[0];
            this.dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dataGridView1.Columns[0].ReadOnly = true;
            this.dataGridView1.Columns[1].ReadOnly = true;
            this.dataGridView1.Columns[2].ReadOnly = true;
            this.dataGridView1.Columns[3].ReadOnly = true;
            this.dataGridView1.Columns[4].ReadOnly = false;
            this.dataGridView1.Columns[5].ReadOnly = true;
            this.dataGridView1.Columns[6].ReadOnly = true;
            this.dataGridView1.Columns[7].ReadOnly = true;
            this.dataGridView1.Columns[8].ReadOnly = true;
            this.dataGridView1.Columns[9].ReadOnly = true;
            this.dataGridView1.Columns[10].ReadOnly = true;
            this.dataGridView1.Columns[11].ReadOnly = true;
            this.dataGridView1.Columns[12].ReadOnly = true;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Blue;
           
           
        }

        private void btnLoadSales_Click(object sender, EventArgs e)
        {
            LoadSales();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadSalesSearch();
        }

        private void LoadSalesSearch()
        {
            var select = "SELECT dbo.Sales.SalesNo as ReceiptNumber,dbo.MenuItems.Description as MenuItemDescription, dbo.ProductList.ProductDesc as ProductDescription, dbo.Sales.QuantitySold as TotalQuantitySold, dbo.Sales.UnitsSold dbo.Sales.UnitPrice," +
                         "dbo.Sales.TotalPrice, dbo.Sales.TotalAmountPaid, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.SubCatName, dbo.Sales.SNO, dbo.Sales.PListID " +
                         "FROM dbo.ProductList INNER JOIN " +
                         "dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID INNER JOIN " +
                         "dbo.Sales ON dbo.MenuItems.ID = dbo.Sales.MenuItemID INNER JOIN " +
                         "dbo.ProductCategory ON dbo.ProductList.ProductID = dbo.ProductCategory.ID INNER JOIN " +
                         "dbo.ProductSubCategory ON dbo.ProductList.ProductSubCategoryID = dbo.ProductSubCategory.ID " +
                         "WHERE (dbo.Sales.DateSold BETWEEN '" + dtDateFrom.Value + "' AND '" + dtDateTo.Value + "') AND (dbo.Sales.NotPaidStatus = 0) and (dbo.Sales.SalesNo like '%" + txtSearch.Text + "%') ORDER BY dbo.Sales.SalesNo asc";

            var dataAdapter = new SqlDataAdapter(select, Program.conn());

            var commandBuilder = new SqlCommandBuilder(dataAdapter);
            var ds = new DataSet();
            dataAdapter.Fill(ds);
            //dataGridView1.ReadOnly = true;
            dataGridView1.DataSource = ds.Tables[0];
            this.dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dataGridView1.Columns[0].ReadOnly = true;
            this.dataGridView1.Columns[1].ReadOnly = true;
            this.dataGridView1.Columns[2].ReadOnly = true;
            this.dataGridView1.Columns[3].ReadOnly = true;
            this.dataGridView1.Columns[4].ReadOnly = false;
            this.dataGridView1.Columns[5].ReadOnly = true;
            this.dataGridView1.Columns[6].ReadOnly = true;
            this.dataGridView1.Columns[7].ReadOnly = true;
            this.dataGridView1.Columns[8].ReadOnly = true;
            this.dataGridView1.Columns[9].ReadOnly = true;
            this.dataGridView1.Columns[10].ReadOnly = true;
            this.dataGridView1.Columns[11].ReadOnly = true;
            this.dataGridView1.Columns[12].ReadOnly = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Decimal QuantitySold = 0;
            Decimal NewQuantitySold = 0;
            Decimal ExistingQuantitySold = 0;
            Decimal NewTotalQuantitySold = 0;
            Decimal QoM = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if(dataGridView1.SelectedCells.Count>0)
                {
                    int xx = dataGridView1.SelectedCells[0].RowIndex;
                    DataGridViewRow yy = dataGridView1.Rows[xx];
                    string Unitssold = Convert.ToString(yy.Cells["Unitssold"].Value);
                    QuantitySold = Convert.ToDecimal(yy.Cells["TotalQuantitySold"].Value);
                    if (string.IsNullOrEmpty(Unitssold))
                    {
                        MessageBox.Show("UnitsSold cannot be empty");
                        if (string.IsNullOrEmpty(txtSearch.Text))
                        {
                            LoadSales();
                        }
                        else
                        {
                            LoadSalesSearch();
                        }
                        return;
                    }
                    string ProductDescription = Convert.ToString(yy.Cells["ProductDescription"].Value);
                    string SNO = Convert.ToString(yy.Cells["SNO"].Value);
                    string ReceiptNumber = Convert.ToString(yy.Cells["ReceiptNumber"].Value);
                    decimal unitprice = Convert.ToDecimal(yy.Cells["unitprice"].Value);
                    decimal TotalPrice = Convert.ToDecimal(yy.Cells["TotalPrice"].Value);
                    decimal totalamountpaid = Convert.ToDecimal(yy.Cells["totalamountpaid"].Value);
                    int PListID = Convert.ToInt32(yy.Cells["PListID"].Value);
                    int MeasureID = Convert.ToInt32(yy.Cells["QuantityMeasure"].Value);

                    //Get Quantity
                    SqlCommand cmd10 = new SqlCommand("SELECT dbo.Quatifiers.Quantity FROM   dbo.MenuItems INNER JOIN dbo.Quatifiers ON dbo.MenuItems.QuantityMeasure = dbo.Quatifiers.ID "+
                    "where dbo.MenuItems.QuantityMeasure = '" + MeasureID + "' and dbo.MenuItems.ProductListID = '" + PListID + "'", Program.conn());
                    cmd10.CommandType = CommandType.Text;
                    SqlDataReader dr4 = cmd10.ExecuteReader();
                    while (dr4.Read())
                    {
                        QoM = Convert.ToDecimal(dr4[0].ToString());
                    }
                    

                    NewQuantitySold = QoM * Convert.ToDecimal(Unitssold);
                    decimal Newtotalamount = 0;
                    decimal totalamountpaidless=0;
                    decimal Newtotalamountpaid = 0;
                    Newtotalamount = unitprice * Convert.ToDecimal(Unitssold);
                    totalamountpaidless = totalamountpaid - TotalPrice;
                    Newtotalamountpaid = totalamountpaidless + Newtotalamount;

                    if (Convert.ToDecimal(Unitssold) < -1)
                    {
                        MessageBox.Show("The quantity can not be a negative value", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (MessageBox.Show("Are you sure you want to Modify the sale quantity of " + ProductDescription + " to  " + Unitssold + "  ?", "Confirm Sale Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {

                        SqlCommand cmd2 = new SqlCommand("update sales set UnitsSold='" + Unitssold + "', QuantitySold='" + NewQuantitySold + "', totalprice='" + Convert.ToString(Newtotalamount) + "' where SNo='" + SNO + "' and SalesNo= '" + ReceiptNumber + "'", Program.conn());
                        cmd2.CommandType = CommandType.Text;
                        cmd2.ExecuteNonQuery();

                        SqlCommand cmd = new SqlCommand("update sales set totalamountpaid='" + Convert.ToString(Newtotalamountpaid) + "' where SalesNo='" + ReceiptNumber + "'", Program.conn());
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();


                        
                        SqlCommand cmd8 = new SqlCommand("SELECT QuantityAvailable FROM ProductList where ID='" + PListID + "'", Program.conn());
                        cmd8.CommandType = CommandType.Text;
                        SqlDataReader dr3 = cmd8.ExecuteReader();
                        while (dr3.Read())
                        {
                            ExistingQuantitySold = Convert.ToDecimal(dr3[0].ToString());
                        }

                        NewTotalQuantitySold = ExistingQuantitySold + QuantitySold - NewQuantitySold;

                        SqlCommand cmd1 = new SqlCommand("update ProductList set QuantityAvailable='" + NewTotalQuantitySold + "' where ID='" + PListID + "'", Program.conn());
                        cmd1.CommandType = CommandType.Text;
                        cmd1.ExecuteNonQuery();

                        if (string.IsNullOrEmpty(txtSearch.Text))
                        {
                            LoadSales();
                        }
                        else
                        {
                            LoadSalesSearch();
                        }
                       
                        return;
                    }
                    else
                    {
                        return;
                    }
                    
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
