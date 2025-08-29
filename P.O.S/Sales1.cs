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
    public partial class Sales1 : Form
    {
        string ID = "0";
        public static bool xxx;
        double sum = 0;
        double sums = 0;
        int unpaid = 0;
        
        public Sales1()
        {
            InitializeComponent();
        }     

       

        private void Sales1_Load(object sender, EventArgs e)
        {
            try
            {
                label3.Text = Program.username;
                LoadCategories();
                LoadQuantifiersCombo();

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
                    string query = "select FullNames, ID from Customers";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn15);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "FullNames");
                    txtCustomer.DisplayMember = "FullNames";
                    txtCustomer.ValueMember = "ID";
                    txtCustomer.DataSource = ds.Tables["FullNames"];
                    txtCustomer.SelectedIndex = -1;
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }
        private void LoadCategories()
        {
            using (SqlConnection conn01 = Program.conn())
            {
                string query = "select Description, SNo from MenuItems where IsActive=1 order by description asc ";
                SqlDataAdapter da = new SqlDataAdapter(query, conn01);
                DataSet ds = new DataSet();
                da.Fill(ds, "Descriptions");
                cboCategory.Properties.DisplayMember = "Description";
                cboCategory.Properties.ValueMember = "SNo";
                cboCategory.Properties.DataSource = ds.Tables["Descriptions"];
                //cboCategory.SelectedIndex = -1;
                cboCategory.EditValue = "";
            }
                
        }
      
     

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboCategory.EditValue = "";
                //LoadListSearch();
                LoadDirectToGridViewFromTextBox();
            }
            else
            {
                cboCategory.EditValue = "";
                //LoadListSearch();
                LoadDirectToGridViewFromTextBox();
            }
        }

        private void LoadDirectToGridViewFromTextBox()
        {
            try
            {
                bool blanks = true;
                decimal qty = 0;
                decimal qty1 = 0;
                decimal Tqty1 = 0;
                decimal ValidateQuantity = 0;
                int count = 0;
                int k = 0;
                string SNO = ""; string VAT = ""; int CatID = 0; int SubCatID = 0; string CategoryName = ""; string SubCatName = ""; string MenuDescription = ""; string ProductDesc = ""; string QuantityAvailable = "";
                string ReOrderLevel = ""; string SP = ""; int PListID = 0; string QuantityMeasure = ""; string SaleCount = ""; int MenuItemID = 0;

                using (SqlConnection conn02 = Program.conn())
                {

                    SqlCommand cmd = new SqlCommand("SELECT DISTINCT dbo.MenuItems.SNo, dbo.MenuItems.Description AS MenuDescription, dbo.ProductList.ProductDesc, " +
                   "dbo.ProductList.QuantityAvailable, dbo.ProductList.ReOrderLevel, dbo.MenuItems.SP, dbo.ProductList.ID AS PListID, " +
                   "dbo.Quatifiers.Quantity, dbo.Quatifiers.Count, dbo.MenuItems.ID AS MenuItemID, dbo.MenuItems.VAT FROM dbo.ProductList RIGHT OUTER JOIN " +
                   "dbo.Quatifiers INNER JOIN dbo.MenuItems ON dbo.Quatifiers.ID = dbo.MenuItems.QuantityMeasure ON dbo.ProductList.ID = dbo.MenuItems.ProductListID " +
                                               "Where ((dbo.MenuItems.SNo ='" + txtSearch.Text + "')) ", conn02);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        SNO = rdr[0].ToString();
                        //CatID = Convert.ToInt32(rdr[1].ToString());
                        //CategoryName = rdr[2].ToString();
                        //SubCatID = Convert.ToInt32(rdr[3].ToString());
                        //SubCatName = rdr[4].ToString();
                        MenuDescription = rdr[1].ToString();
                        ProductDesc = rdr[2].ToString();
                        QuantityAvailable = rdr[3].ToString();
                        ReOrderLevel = rdr[4].ToString();
                        SP = rdr[5].ToString();
                        PListID = Convert.ToInt32(rdr[6].ToString());
                        QuantityMeasure = rdr[7].ToString();
                        SaleCount = rdr[8].ToString();
                        MenuItemID = Convert.ToInt32(rdr[9].ToString());
                        VAT = rdr[10].ToString();
                        k = k + 1;


                    }
                }


                if (k > 1)
                {
                    MessageBox.Show("The product selected has more than one menu item. Kindly select the items from the list");
                    return;
                    /////remove blank rows



                }

                int rowIndex = this.dataGridView1.Rows.Add();
                var row = this.dataGridView1.Rows[rowIndex];



                if (k >= 1)
                {
                    if (Convert.ToDecimal(QuantityAvailable) <= Convert.ToDecimal(ReOrderLevel))
                    {
                        MessageBox.Show("The Available Quantity is less than the limit");
                        txtSearch.Text = "";
                        foreach (DataGridViewRow _row in dataGridView1.Rows)
                        {
                            blanks = true;
                            for (int i = 0; i <= _row.Cells.Count - 1; i++)
                            {
                                if (_row.Cells[i].Value != null && !string.IsNullOrEmpty(_row.Cells[i].Value.ToString()))
                                {
                                    blanks = false;
                                    break;
                                }
                            }
                            if (blanks)
                            {
                                if (!_row.IsNewRow)
                                {
                                    dataGridView1.Rows.Remove(_row);
                                }
                            }
                        }
                        txtSearch.Text = "";
                        return;


                    }

                    if (dataGridView1.Rows.Count == 1)
                    {
                        row.Cells["Column2"].Value = SNO;
                        row.Cells["Column3"].Value = MenuDescription;
                        row.Cells["Column11"].Value = ProductDesc;
                        row.Cells["Column4"].Value = QuantityMeasure;
                        row.Cells["Column5"].Value = SP;
                        row.Cells["Column8"].Value = PListID;
                        //row.Cells["Column7"].Value = SubCatID;
                        //row.Cells["Column1"].Value = CatID;
                        row.Cells["MenuItemID"].Value = MenuItemID;
                        row.Cells["Column9"].Value = QuantityAvailable;
                        row.Cells["Column10"].Value = SaleCount;                       

                        sums += Convert.ToDouble(row.Cells["Column5"].Value);
                        row.Cells["Column12"].Value = VAT;
                    }
                    else
                    {
                        foreach (DataGridViewRow rows in dataGridView1.Rows)
                        {
                            if (rowIndex == rows.Index)
                            {
                                break;
                            }
                            else
                            {
                                double retailprice = 0;


                                if (rows.Cells[0].Value.ToString().Equals(SNO))
                                {
                                    xxx = true;

                                    if (rows.Cells[dataGridView1.Columns["Column8"].Index].Value.Equals(PListID))
                                    {

                                        foreach (DataGridViewRow _rows in dataGridView1.Rows)
                                        {

                                            if (_rows.Cells[0].Value != null && !string.IsNullOrEmpty(_rows.Cells[0].Value.ToString()))
                                            {
                                                if (_rows.Cells[dataGridView1.Columns["Column8"].Index].Value.Equals(PListID))
                                                {
                                                    if (Convert.ToDouble(_rows.Cells[dataGridView1.Columns["Column2"].Index].Value) != Convert.ToDouble(SNO))
                                                    {
                                                        qty1 = Convert.ToDecimal(_rows.Cells[3].Value);
                                                        Tqty1 = Tqty1 + qty1;
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    qty += Convert.ToDecimal(rows.Cells[3].Value) + Convert.ToDecimal(QuantityMeasure);
                                    count += Convert.ToInt32(rows.Cells[4].Value) + Convert.ToInt32(SaleCount);
                                    retailprice = Convert.ToDouble(rows.Cells[5].Value);

                                    ValidateQuantity = Tqty1 + qty;
                                    //if (qty > Convert.ToDecimal(QuantityAvailable))
                                    if (ValidateQuantity > Convert.ToDecimal(QuantityAvailable))
                                    {
                                        MessageBox.Show("The Available Quantity " + QuantityAvailable + " is less than what you want to sell " + ValidateQuantity + " for the product: " + ProductDesc + "");
                                        cboCategory.EditValue = "";
                                        break;
                                        
                                    }
                                    rows.Cells[3].Value = qty;
                                    rows.Cells[4].Value = count;

                                    sums += retailprice;




                                    break;
                                }
                                else
                                {
                                    xxx = false;
                                }
                            }
                        }
                    }

                    if (xxx == true)
                    {
                    }
                    else
                    {
                        if (dataGridView1.Rows.Count == 1)
                        {
                        }
                        else
                        {

                            row.Cells["Column2"].Value = SNO;
                            row.Cells["Column3"].Value = MenuDescription;
                            row.Cells["Column11"].Value = ProductDesc;
                            row.Cells["Column4"].Value = QuantityMeasure;
                            row.Cells["Column5"].Value = SP;
                            row.Cells["Column8"].Value = PListID;
                            //row.Cells["Column7"].Value = SubCatID;
                            //row.Cells["Column1"].Value = CatID;
                            row.Cells["MenuItemID"].Value = MenuItemID;
                            row.Cells["Column9"].Value = QuantityAvailable;
                            row.Cells["Column12"].Value = VAT;
                            sums += Convert.ToDouble(row.Cells["Column5"].Value);

                            if (row.Cells[dataGridView1.Columns["Column8"].Index].Value.Equals(PListID))
                            {

                                foreach (DataGridViewRow _rows in dataGridView1.Rows)
                                {

                                    if (_rows.Cells[0].Value != null && !string.IsNullOrEmpty(_rows.Cells[0].Value.ToString()))
                                    {
                                        if (_rows.Cells[dataGridView1.Columns["Column8"].Index].Value.Equals(PListID))
                                        {
                                            if (Convert.ToDouble(_rows.Cells[dataGridView1.Columns["Column2"].Index].Value) != Convert.ToDouble(SNO))
                                            {
                                                qty1 = Convert.ToDecimal(_rows.Cells[3].Value);
                                                Tqty1 = Tqty1 + qty1;
                                            }
                                        }
                                    }
                                }
                            }


                            ValidateQuantity = Tqty1 + Convert.ToDecimal(QuantityMeasure);
                            if (ValidateQuantity > Convert.ToDecimal(QuantityAvailable))
                            {
                                MessageBox.Show("The Available Quantity " + QuantityAvailable + " is less than what you want to sell " + ValidateQuantity + " for the product: " + ProductDesc + "");
                                //row.Cells[3].Value = QuantityMeasure;
                                //row.Cells[4].Value = SaleCount;
                            }


                        }
                    }
                    txtSearch.Text = "";
                }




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

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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
            }

        }

        private void LoadDirectToGridViewFromComboBox()
        {
            try
            {
                bool blanks = true;
                decimal qty = 0;
                decimal qty1 = 0;
                decimal Tqty1 = 0;
                decimal ValidateQuantity = 0;
                int Count = 0;
                int k = 0;                
                string SNO = ""; string VAT = "";  int CatID = 0; int SubCatID = 0; string CategoryName = ""; string SubCatName = ""; string MenuDescription = ""; string ProductDesc = ""; string QuantityAvailable = "";
                string ReOrderLevel = ""; string SP = ""; string wp = ""; int PListID = 0; string QuantityMeasure = ""; string SaleCount = ""; int MenuItemID = 0;

                using (SqlConnection conn03 = Program.conn())
                {
                    SqlCommand cmd = new SqlCommand(
                   "SELECT DISTINCT dbo.MenuItems.SNo, dbo.MenuItems.Description AS MenuDescription, dbo.ProductList.ProductDesc, " + 
                   "dbo.ProductList.QuantityAvailable, dbo.ProductList.ReOrderLevel, dbo.MenuItems.SP, dbo.ProductList.ID AS PListID, " +
                   "dbo.Quatifiers.Quantity, dbo.Quatifiers.Count, dbo.MenuItems.ID AS MenuItemID, dbo.MenuItems.VAT FROM dbo.ProductList RIGHT OUTER JOIN " +
                   "dbo.Quatifiers INNER JOIN dbo.MenuItems ON dbo.Quatifiers.ID = dbo.MenuItems.QuantityMeasure ON dbo.ProductList.ID = dbo.MenuItems.ProductListID "+
                   "Where ((dbo.MenuItems.SNo ='" + cboCategory.EditValue + "')) ", conn03);
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader rdr = null;
                    rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        SNO = rdr[0].ToString();
                        //CatID = Convert.ToInt32(rdr[1].ToString());
                        //CategoryName = rdr[2].ToString();
                        //SubCatID = Convert.ToInt32(rdr[3].ToString());
                        //SubCatName = rdr[4].ToString();
                        MenuDescription = rdr[1].ToString();
                        ProductDesc = rdr[2].ToString();
                        QuantityAvailable = rdr[3].ToString();
                        ReOrderLevel = rdr[4].ToString();
                        SP = rdr[5].ToString();
                        PListID = Convert.ToInt32(rdr[6].ToString());
                        QuantityMeasure = rdr[7].ToString();
                        SaleCount = rdr[8].ToString();
                        MenuItemID = Convert.ToInt32(rdr[9].ToString());
                        VAT= rdr[10].ToString();
                        k = k + 1;


                    }
                }
                   

                if (k > 1)
                {
                    MessageBox.Show("The product selected has more than one menu item. Kindly select the items from the list");
                    return;
                    /////remove blank rows



                }

                int rowIndex = this.dataGridView1.Rows.Add();
                var row = this.dataGridView1.Rows[rowIndex];
                
                

                if (k >= 1)
                {
                    if (Convert.ToDecimal(QuantityAvailable) <= Convert.ToDecimal(ReOrderLevel))
                    {
                        MessageBox.Show("The Available Quantity is less than the limit");                        
                        cboCategory.EditValue = "";
                        foreach (DataGridViewRow _row in dataGridView1.Rows)
                        {
                            blanks = true;
                            for (int i = 0; i <= _row.Cells.Count - 1; i++)
                            {
                                if (_row.Cells[i].Value != null && !string.IsNullOrEmpty(_row.Cells[i].Value.ToString()))
                                {
                                    blanks = false;
                                    break;
                                }
                            }
                            if (blanks)
                            {
                                if (!_row.IsNewRow)
                                {
                                    dataGridView1.Rows.Remove(_row);
                                }
                            }
                        }
                        txtSearch.Text = "";
                        return;


                    }

                    if (dataGridView1.Rows.Count == 1)
                    {
                        row.Cells["Column2"].Value = SNO;
                        row.Cells["Column3"].Value = MenuDescription;
                        row.Cells["Column11"].Value = ProductDesc;
                        row.Cells["Column4"].Value = QuantityMeasure;
                        row.Cells["Column5"].Value = SP;                       
                        row.Cells["Column8"].Value = PListID;
                        //row.Cells["Column7"].Value = SubCatID;
                        //row.Cells["Column1"].Value = CatID;
                        row.Cells["MenuItemID"].Value = MenuItemID;
                        row.Cells["Column9"].Value = QuantityAvailable;
                        row.Cells["Column10"].Value = SaleCount;                        
                        cboCategory.EditValue = "";
                        sums += Convert.ToDouble(row.Cells["Column5"].Value);
                        row.Cells["Column12"].Value = VAT;
                        //txtTots.Text = sums.ToString();

                    }
                    else
                    {
                        foreach (DataGridViewRow rows in dataGridView1.Rows)
                        {
                            if (rowIndex == rows.Index)
                            {
                                break;
                            }
                            else
                            {
                                double retailprice = 0;
                               

                                if (rows.Cells[0].Value.ToString().Equals(SNO))
                                {
                                    xxx = true;

                                    if (rows.Cells[dataGridView1.Columns["Column8"].Index].Value.Equals(PListID))
                                    {                                       
                                        
                                        foreach (DataGridViewRow _rows in dataGridView1.Rows)
                                        {

                                            if(_rows.Cells[0].Value != null && !string.IsNullOrEmpty(_rows.Cells[0].Value.ToString()))
                                            {
                                                if (_rows.Cells[dataGridView1.Columns["Column8"].Index].Value.Equals(PListID))
                                                {
                                                    if (Convert.ToDouble(_rows.Cells[dataGridView1.Columns["Column2"].Index].Value) != Convert.ToDouble(SNO))
                                                    {
                                                        qty1 = Convert.ToDecimal(_rows.Cells[3].Value);
                                                        Tqty1 = Tqty1+ qty1;
                                                    }
                                                }
                                            }                                         
                                        }
                                    }

                                    qty += Convert.ToDecimal(rows.Cells[3].Value) + Convert.ToDecimal(QuantityMeasure);
                                    Count += Convert.ToInt32(rows.Cells[4].Value) + Convert.ToInt32(SaleCount);
                                    retailprice = Convert.ToDouble(rows.Cells[5].Value);

                                    ValidateQuantity = Tqty1 + qty;
                                    //if (qty > Convert.ToDecimal(QuantityAvailable))
                                    if (ValidateQuantity > Convert.ToDecimal(QuantityAvailable))
                                    {
                                        MessageBox.Show("The Available Quantity "+ QuantityAvailable  + " is less than what you want to sell "+ ValidateQuantity + " for the product: " + ProductDesc  + "");
                                        cboCategory.EditValue = "";
                                        break;

                                    }
                                    rows.Cells[3].Value = qty;
                                    rows.Cells[4].Value = Count;
                                    cboCategory.EditValue = "";
                                    sums += retailprice;                             

                                    //Get totals

                                    //txtTots.Text = sums.ToString();
                                    break;
                                }
                                else
                                {
                                    xxx = false;
                                }
                            }
                        }
                    }

                    if (xxx == true)
                    {
                    }
                    else
                    {
                        if (dataGridView1.Rows.Count == 1)
                        {
                        }
                        else
                        {

                            row.Cells["Column2"].Value = SNO;
                            row.Cells["Column3"].Value = MenuDescription;
                            row.Cells["Column11"].Value = ProductDesc;
                            row.Cells["Column4"].Value = QuantityMeasure;
                            row.Cells["Column5"].Value = SP;                            
                            row.Cells["Column8"].Value = PListID;
                            //row.Cells["Column7"].Value = SubCatID;
                            //row.Cells["Column1"].Value = CatID;
                            row.Cells["MenuItemID"].Value = MenuItemID;
                            row.Cells["Column9"].Value = QuantityAvailable;
                            row.Cells["Column10"].Value = SaleCount;
                            row.Cells["Column12"].Value = VAT;
                            cboCategory.EditValue = "";
                            sums += Convert.ToDouble(row.Cells["Column5"].Value);
                            //txtTots.Text = sums.ToString();



                            if (row.Cells[dataGridView1.Columns["Column8"].Index].Value.Equals(PListID))
                            {

                                foreach (DataGridViewRow _rows in dataGridView1.Rows)
                                {

                                    if (_rows.Cells[0].Value != null && !string.IsNullOrEmpty(_rows.Cells[0].Value.ToString()))
                                    {
                                        if (_rows.Cells[dataGridView1.Columns["Column8"].Index].Value.Equals(PListID))
                                        {
                                            if (Convert.ToDouble(_rows.Cells[dataGridView1.Columns["Column2"].Index].Value) != Convert.ToDouble(SNO))
                                            {
                                                qty1 = Convert.ToDecimal(_rows.Cells[3].Value);
                                                Tqty1 = Tqty1 + qty1;
                                            }
                                        }
                                    }
                                }
                            }


                            ValidateQuantity = Tqty1 + Convert.ToDecimal(QuantityMeasure);                            
                            if (ValidateQuantity > Convert.ToDecimal(QuantityAvailable))
                            {
                                MessageBox.Show("The Available Quantity " + QuantityAvailable + " is less than what you want to sell " + ValidateQuantity + " for the product: " + ProductDesc + "");
                              
                            }                            
                            cboCategory.EditValue = "";                           
                            
                        }
                    }
                    txtSearch.Text = "";
                }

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

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                /////remove blank rows
                cboCategory.EditValue = "";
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
            }

        }

     

        private void cboCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadDirectToGridViewFromComboBox();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.label2.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }

       

        private void btnPay_Click(object sender, EventArgs e)
        {
            try
            {
                decimal totalPaid = 0;
                string RecNo = "";
                Program.sum = 0;
                if (dataGridView1.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {

                        Program.sum += Convert.ToDouble(row.Cells[dataGridView1.Columns["Column6"].Index].Value);

                    }

                    //Program.sum = sum;
                    if (chkPaid.Checked == true)
                    {
                        if (string.IsNullOrEmpty(txtCustomer.Text))
                        {
                            MessageBox.Show("Customer Details required");
                            return;
                        }
                    }

                    if (Program.sum == 0)
                    {
                        MessageBox.Show("Total sale cannot be Zero");
                        return;
                    }

                    Program.Unpaid = chkPaid.Checked;
                    Change frm = new Change();
                    
                    frm.ShowDialog();

                    using (SqlConnection conn04 = Program.conn())
                    {
                        SqlCommand cmd4 = new SqlCommand("NEXTNO", conn04);
                        cmd4.CommandType = CommandType.StoredProcedure;
                        cmd4.ExecuteNonQuery();
                    }

                    using (SqlConnection conn05 = Program.conn())
                    {
                        SqlCommand cmd3 = new SqlCommand("select serialno from serialno", conn05);
                        cmd3.CommandType = CommandType.Text;
                        SqlDataReader dr3 = cmd3.ExecuteReader();
                        while (dr3.Read())
                        {
                            RecNo = dr3[0].ToString();
                        }
                    }
                    

                    if (Program.txttotals <= 0)
                    {
                        MessageBox.Show("You can not make a sale of worthy " + Program.txttotals.ToString() + " Shillings");
                        return;
                    }
                    if (MessageBox.Show("Are you sure you want to make a sale worth " + Program.txttotals.ToString() + " Shillings ?", "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            string quantity = "";
                            double QuantitySold =0;
                            decimal VATAmount = 0;
                            decimal NetAmount = 0;

                            //QuantitySold = (Convert.ToDouble(row.Cells[dataGridView1.Columns["Column4"].Index].Value) * Convert.ToDouble(row.Cells[dataGridView1.Columns["Column10"].Index].Value));
                            QuantitySold = (Convert.ToDouble(row.Cells[dataGridView1.Columns["Column4"].Index].Value));

                            VATAmount = (Convert.ToDecimal(row.Cells[dataGridView1.Columns["Column12"].Index].Value) * Convert.ToDecimal(row.Cells[dataGridView1.Columns["Column6"].Index].Value))/100;
                            NetAmount = Convert.ToDecimal(row.Cells[dataGridView1.Columns["Column6"].Index].Value) - VATAmount;
                            SqlCommand cmd = new SqlCommand("select QuantityAvailable  from ProductList where ID='" + row.Cells[dataGridView1.Columns["Column8"].Index].Value + "'", Program.conn());
                            cmd.CommandType = CommandType.Text;
                            SqlDataReader dr = cmd.ExecuteReader();

                            while (dr.Read())
                            {
                                quantity = dr[0].ToString();
                                //if (Convert.ToDouble(row.Cells[dataGridView1.Columns["Column4"].Index].Value) > Convert.ToDouble(quantity))
                                if (QuantitySold > Convert.ToDouble(quantity))
                                    {
                                    MessageBox.Show("The quantity for " + row.Cells[dataGridView1.Columns["Column3"].Index].Value + "   you want to sell is more than available quantity");
                                    return;
                                }
                                else
                                {

                                    if (ID == "0")
                                    {
                                        double qt = 0;
                                        //qt = Convert.ToDouble(quantity) - Convert.ToDouble(row.Cells[dataGridView1.Columns["Column4"].Index].Value);
                                        qt = Convert.ToDouble(quantity) - QuantitySold;
                                        SqlCommand cmd1 = new SqlCommand("Insert into sales(PListID,SNO,QuantitySold,UnitPrice,TotalPrice,SoldBy,Modified,DateSold,SalesNo,Customer,MenuItemID,NotPaidStatus,TotalAmountPaid,UnitsSold,Status,NetAmout,VATAmout,CustID,Change,CustomerTotals) values( '" + row.Cells[dataGridView1.Columns["Column8"].Index].Value + "', '" + row.Cells[dataGridView1.Columns["Column2"].Index].Value + "','" + row.Cells[dataGridView1.Columns["Column4"].Index].Value + "','" + row.Cells[dataGridView1.Columns["Column5"].Index].Value + "','" + row.Cells[dataGridView1.Columns["Column6"].Index].Value + "', '" + Program.username + "','" + Program.username + "','" + DateTime.Today.ToString("MM-dd-yyyy") + "', '" + RecNo + "', '" + txtCustomer.Text + "', '" + row.Cells[dataGridView1.Columns["MenuItemID"].Index].Value + "','" + chkPaid.Checked + "', '" + Program.TotalPaid + "','" + row.Cells[dataGridView1.Columns["Column10"].Index].Value + "', 'Retail', '" + NetAmount + "', '"+ VATAmount +"', '" + txtCustomer.SelectedValue + "', '"+ Program.change + "', '" + Program.CustomerTotals + "' )", Program.conn());
                                        cmd1.CommandType = CommandType.Text;
                                        cmd1.ExecuteNonQuery();

                                        SqlCommand cmd2 = new SqlCommand("update ProductList set QuantityAvailable='" + qt + "' where ID='" + row.Cells[dataGridView1.Columns["Column8"].Index].Value + "'", Program.conn());
                                        cmd2.CommandType = CommandType.Text;
                                        cmd2.ExecuteNonQuery();
                                        ID = "0";
                                    }

                                }

                            }
                        }

                        dataGridView1.Rows.Clear();
                        dataGridView1.Refresh();

                        txtCustomer.Text = "";
                        MessageBox.Show("Sale Completed successful", "Sale");

                        if (chkPaid.Checked == false)
                        {
                            PrintReceiptCash(RecNo, Program.change, Program.CustomerTotals, Program.totalsForUnpaid, Properties.Settings.Default.Print);
                        }
                        else
                        {
                            PrintReceiptNotPaid(RecNo, Program.change, Program.CustomerTotals, Program.totalsForUnpaid);
                        }

                        RecNo = "";
                    }

                    else
                    {
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("No sale is selected", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                txtTots.Text="";
                txtCustomer.SelectedIndex=-1;
            }
           
            catch (Exception ex)
            {
                txtTots.Text = "";
                txtCustomer.SelectedIndex = -1;
                MessageBox.Show(ex.ToString());

            }           
        }

        private void PrintReceiptCash(string Recno, double change, double CustomerTotals, double UnpaidTotals, int print)
        {
            ReportDocument report = new ReportDocument();
            CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

            report.Load(Environment.CurrentDirectory + "\\Reports\\CashSaleReceipt.rpt");
            report.FileName = Environment.CurrentDirectory + "\\Reports\\CashSaleReceipt.rpt";

            ConInfo.ConnectionInfo.UserID = Properties.Settings.Default.UserName;
            ConInfo.ConnectionInfo.Password = Properties.Settings.Default.Password;
            ConInfo.ConnectionInfo.ServerName = Properties.Settings.Default.Server;
            ConInfo.ConnectionInfo.DatabaseName = Properties.Settings.Default.Db;



            report.Database.Tables[0].ApplyLogOnInfo(ConInfo);
            //report.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;


            report.SetParameterValue("@ReceiptNo", Recno);
            report.SetParameterValue("@Change", Convert.ToDecimal(change));
            report.SetParameterValue("@CustomerTotals", Convert.ToDecimal(CustomerTotals));
            report.SetParameterValue("@UnpaidT", Convert.ToDecimal(UnpaidTotals));
           


            frmViewer frm = new frmViewer();
            frm.crystalReportViewer1.ReportSource = report;
            frm.crystalReportViewer1.Refresh();

            if (print==1)
            {
                report.PrintToPrinter(1, true, 0, 0);
            }
            //report.PrintToPrinter(1, true, 0, 0);
            //frm.ShowDialog();



        }


        private void PrintReceiptNotPaid(string Recno, double change, double CustomerTotals, double UnpaidTotals)
        {
            ReportDocument report = new ReportDocument();
            CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

            report.Load(Environment.CurrentDirectory + "\\Reports\\CashSaleReceiptNotPaid.rpt");
            report.FileName = Environment.CurrentDirectory + "\\Reports\\CashSaleReceiptNotPaid.rpt";

            ConInfo.ConnectionInfo.UserID = Properties.Settings.Default.UserName;
            ConInfo.ConnectionInfo.Password = Properties.Settings.Default.Password;
            ConInfo.ConnectionInfo.ServerName = Properties.Settings.Default.Server;
            ConInfo.ConnectionInfo.DatabaseName = Properties.Settings.Default.Db;



            report.Database.Tables[0].ApplyLogOnInfo(ConInfo);
            report.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;  
            report.SetParameterValue("@ReceiptNo", Recno);
            report.SetParameterValue("@Change", Convert.ToDecimal(change));
            report.SetParameterValue("@CustomerTotals", Convert.ToDecimal(CustomerTotals));
            report.SetParameterValue("@UnpaidT", Convert.ToDecimal(UnpaidTotals));
            report.PrintToPrinter(1, true, 0, 0);

            //frmViewer frm = new frmViewer();
            //frm.crystalReportViewer1.ReportSource = report;
            //frm.ShowDialog();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells[dataGridView1.Columns["Column2"].Index].Value == null)
                    {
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
                    }
                    else
                    {
                        if (Convert.ToString(row.Cells[4].Value) == "")
                        {
                            row.Cells[4].Value = 1;
                        }
                        row.Cells[dataGridView1.Columns["Column6"].Index].Value = (Convert.ToDouble(row.Cells[dataGridView1.Columns["Column10"].Index].Value)) * (Convert.ToDouble(row.Cells[dataGridView1.Columns["Column5"].Index].Value));
                        //sums += Convert.ToDouble(dataGridView1.Rows[i].Cells[5].Value);
                        //txtTots.Text = sums.ToString();
                    }



                }

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    sums = 0;
                    sum += Convert.ToDouble(dataGridView1.Rows[i].Cells[4].Value);
                   
                }

                decimal TotalSum = 0;
                if (dataGridView1.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {

                        TotalSum += Convert.ToDecimal(row.Cells[dataGridView1.Columns["Column6"].Index].Value);

                    }
                    txtTots.Text = Convert.ToString(TotalSum);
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
                double sum = 0;
                decimal TotalSum = 0;
                foreach (DataGridViewRow item in this.dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.RemoveAt(item.Index);
                }

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    sum += Convert.ToDouble(dataGridView1.Rows[i].Cells[4].Value);
                }

                
                if (dataGridView1.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {

                        TotalSum += Convert.ToDecimal(row.Cells[dataGridView1.Columns["Column6"].Index].Value);

                    }
                    txtTots.Text = Convert.ToString(TotalSum);
                }
                else
                {
                    TotalSum = 0;
                    txtTots.Text = Convert.ToString(TotalSum);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

       

        private void cboCategory_EditValueChanged(object sender, EventArgs e)
        {
            LoadDirectToGridViewFromComboBox();
            decimal TotalSum = 0;
            if (dataGridView1.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {

                    TotalSum += Convert.ToDecimal(row.Cells[dataGridView1.Columns["Column6"].Index].Value);

                }
                txtTots.Text = Convert.ToString(TotalSum);
            }

        }

        private void dataGridView1_CellValidated(object sender, DataGridViewCellEventArgs e)
        {
            decimal qty1 = 0;
            decimal qty2 = 0;
            decimal qty3 = 0;
            decimal quantifier = 0;
            decimal quantifier1 = 0;
            int count = 0;
            int count1 = 0;
            decimal TotalQuantity = 0;
            try
            {
                string PlistID = dataGridView1.CurrentRow.Cells[10].Value.ToString();
                string SNO = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells[dataGridView1.Columns["Column2"].Index].Value == null)
                    {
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
                    }
                    else
                    {
                        if (Convert.ToString(row.Cells[4].Value) == "")
                        {
                            row.Cells[4].Value = 1;
                        }

                        using (SqlConnection conn06 = Program.conn())
                        {
                            SqlCommand cmd = new SqlCommand("SELECT dbo.Quatifiers.Quantity, dbo.Quatifiers.Count FROM   dbo.Quatifiers INNER JOIN dbo.MenuItems ON dbo.Quatifiers.ID = dbo.MenuItems.QuantityMeasure Where ((dbo.MenuItems.SNo ='" + row.Cells[dataGridView1.Columns["Column2"].Index].Value + "')) ", conn06);
                            cmd.CommandType = CommandType.Text;
                            SqlDataReader rdr = null;
                            rdr = cmd.ExecuteReader();
                            while (rdr.Read())
                            {
                                quantifier = Convert.ToDecimal(rdr[0].ToString());
                                count = Convert.ToInt32(rdr[1].ToString());
                            }
                        }
                                           

                        if (((String)row.Cells[dataGridView1.Columns["Column2"].Index].Value != null) && ((String)row.Cells[dataGridView1.Columns["Column3"].Index].Value != null) && (row.Cells[dataGridView1.Columns["Column9"].Index].Value != null) && (row.Cells[dataGridView1.Columns["Column4"].Index].Value != null) && (row.Cells[dataGridView1.Columns["Column10"].Index].Value != null) && (row.Cells[dataGridView1.Columns["Column5"].Index].Value != null) && (row.Cells[dataGridView1.Columns["Column6"].Index].Value != null))
                        {
                            //if (Convert.ToDecimal(row.Cells[3].Value) != Convert.ToDecimal(row.Cells[4].Value))
                            //{
                            //row.Cells[3].Value = quantifier;
                            qty1 = quantifier * Convert.ToDecimal(row.Cells[4].Value);
                            row.Cells[3].Value = qty1;
                            //qty1 = Convert.ToDecimal(row.Cells[3].Value);

                                
                                foreach (DataGridViewRow _row1 in dataGridView1.Rows)
                                  {
                                     if(Convert.ToDouble(_row1.Cells[dataGridView1.Columns["Column8"].Index].Value) == Convert.ToDouble(PlistID))
                                       {
                                          using (SqlConnection conn077 = Program.conn())
                                            {
                                                SqlCommand cmd = new SqlCommand("SELECT dbo.Quatifiers.Quantity, dbo.Quatifiers.Count FROM   dbo.Quatifiers INNER JOIN dbo.MenuItems ON dbo.Quatifiers.ID = dbo.MenuItems.QuantityMeasure Where ((dbo.MenuItems.SNo ='" + _row1.Cells[dataGridView1.Columns["Column2"].Index].Value + "')) ", conn077);
                                                cmd.CommandType = CommandType.Text;
                                                SqlDataReader rdr = null;
                                                rdr = cmd.ExecuteReader();
                                                while (rdr.Read())
                                                {
                                                   quantifier1 = Convert.ToDecimal(rdr[0].ToString());
                                                   count1 = Convert.ToInt32(rdr[1].ToString());
                                                }
                                             }

                                    qty2 = quantifier1 * Convert.ToDecimal(_row1.Cells[4].Value);
                                         //qty2 = Convert.ToDecimal(_row1.Cells[3].Value); 
                                         qty3 = qty3 + qty2;
                                       }
                                  }
                            if (qty1!= qty3)
                            {
                                TotalQuantity = qty3;
                            }


                            if (qty1 == qty3)
                            {
                                TotalQuantity = qty1;
                            }
                            if (Convert.ToDouble(SNO)== Convert.ToDouble(row.Cells[dataGridView1.Columns["Column2"].Index].Value))
                            {
                                //if (qty1 > Convert.ToDecimal(row.Cells[2].Value))
                                if (TotalQuantity > Convert.ToDecimal(row.Cells[2].Value))
                                {
                                    //MessageBox.Show("The Available Quantity " + row.Cells[2].Value.ToString() + " is less than the quantity you want to sell which is " + Convert.ToDecimal(row.Cells[4].Value.ToString()) + ". You are not allowed to sell more than what is in stock.", "Units Sold", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    MessageBox.Show("The Available Quantity " + row.Cells[2].Value.ToString() + " is less than the total quantity you want to sell which is " + TotalQuantity + " for the product " + (String)row.Cells[dataGridView1.Columns["Column11"].Index].Value  + ". You are not allowed to sell more than what is in stock.", "Units Sold", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    row.Cells[4].Value = count;
                                    row.Cells[3].Value = quantifier;
                                    //return;
                                }
                                else
                                {
                                    //row.Cells[3].Value = qty1;
                                    //row.Cells[3].Value = quantifier;
                                }
                            }
                                
                            //}


                        }
                    }

                    TotalQuantity = 0;
                    qty1 = 0;
                    qty2 = 0;
                    qty3 = 0;
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());

            }
        }

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["Column10"].Index)
            {
                int i;
                if (!int.TryParse(Convert.ToString(e.FormattedValue), out i) || i < 1)
                {
                    e.Cancel = true;
                    MessageBox.Show("Units sold must be numeric value, a non negative value and not a decimal value", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            Customer frm = new Customer();
            frm.BackColor = Color.FromArgb(0, 192, 192);
            frm.ShowDialog();
            LoadQuantifiersCombo();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}
