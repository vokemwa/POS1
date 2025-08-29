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

    public partial class Sales : Form
    {
        string ID = "0";
        public static bool xxx;
        public Sales()
        {
            InitializeComponent();
        }

       private void Sales_Load(object sender, EventArgs e)
        {
            //LoadList();
            try
            {
                LoadCategories();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }



        }

        private void LoadCategories()
        {
            string query = "select CategoryName, ID from ProductCategory";
            SqlDataAdapter da = new SqlDataAdapter(query, Program.conn());
            DataSet ds = new DataSet();
            da.Fill(ds, "Category");
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "ID";
            cboCategory.DataSource = ds.Tables["Category"];
            cboCategory.SelectedIndex = -1;
        }
        private void LoadList()
        {
            try
            {
                lstView.Items.Clear();
                SqlCommand cmd = new SqlCommand("SELECT dbo.ProductList.SerialNo, dbo.ProductCategory.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.ID AS SubCatID, dbo.ProductSubCategory.SubCatName, dbo.MenuItems.Description AS MenuDescription, dbo.ProductList.ProductDesc, dbo.ProductList.QuantityAvailable, " +
                                 "dbo.ProductList.ReOrderLevel, dbo.ProductList.SP, dbo.ProductList.ID AS PListID,dbo.MenuItems.QuantityMeasure,dbo.MenuItems.ID as MenuItemID FROM dbo.ProductSubCategory INNER JOIN dbo.ProductList ON dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID INNER JOIN dbo.ProductCategory ON dbo.ProductSubCategory.CategoryID = dbo.ProductCategory.ID RIGHT OUTER JOIN " +
                                 "dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID Where dbo.ProductCategory.ID='" + cboCategory.SelectedValue + "'", Program.conn());
                cmd.CommandType = CommandType.Text;
                SqlDataReader rdr = null;
                rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {

                    ListViewItem lvi = new ListViewItem(rdr["SerialNo"].ToString());
                    lvi.SubItems.Add(rdr["ID"].ToString());
                    lvi.SubItems.Add(rdr["CategoryName"].ToString());
                    lvi.SubItems.Add(rdr["SubCatID"].ToString());
                    lvi.SubItems.Add(rdr["SubCatName"].ToString());
                    lvi.SubItems.Add(rdr["MenuDescription"].ToString());
                    lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                    lvi.SubItems.Add(rdr["QuantityAvailable"].ToString());
                    lvi.SubItems.Add(rdr["ReOrderLevel"].ToString());
                    lvi.SubItems.Add(rdr["SP"].ToString());
                    lvi.SubItems.Add(rdr["PListID"].ToString());
                    lvi.SubItems.Add(rdr["QuantityMeasure"].ToString());
                    lvi.SubItems.Add(rdr["MenuItemID"].ToString());
                    lstView.Items.Add(lvi);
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
                lstView.Items.Clear();
                SqlCommand cmd = new SqlCommand("SELECT dbo.MenuItems.SNo, dbo.ProductCategory.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.ID AS SubCatID, dbo.ProductSubCategory.SubCatName, dbo.MenuItems.Description AS MenuDescription, dbo.ProductList.ProductDesc, dbo.ProductList.QuantityAvailable, " +
                                 "dbo.ProductList.ReOrderLevel, dbo.MenuItems.SP, dbo.ProductList.ID AS PListID,dbo.MenuItems.QuantityMeasure,dbo.MenuItems.ID as MenuItemID FROM dbo.ProductSubCategory INNER JOIN dbo.ProductList ON dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID INNER JOIN dbo.ProductCategory ON dbo.ProductSubCategory.CategoryID = dbo.ProductCategory.ID RIGHT OUTER JOIN " +
                                 "dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID Where ((dbo.MenuItems.SNo like  '%" + txtSearch.Text + "%') or (dbo.ProductCategory.CategoryName like '%" + txtSearch.Text + "%') or (dbo.ProductList.ProductDesc LIKE '%" + txtSearch.Text + "%')) ", Program.conn());
                cmd.CommandType = CommandType.Text;
                SqlDataReader rdr = null;
                rdr = cmd.ExecuteReader();
                if (rdr.HasRows)
                {
                    while (rdr.Read())
                    {

                        ListViewItem lvi = new ListViewItem(rdr["SNo"].ToString());
                        lvi.SubItems.Add(rdr["ID"].ToString());
                        lvi.SubItems.Add(rdr["CategoryName"].ToString());
                        lvi.SubItems.Add(rdr["SubCatID"].ToString());
                        lvi.SubItems.Add(rdr["SubCatName"].ToString());
                        lvi.SubItems.Add(rdr["MenuDescription"].ToString());
                        lvi.SubItems.Add(rdr["ProductDesc"].ToString());
                        lvi.SubItems.Add(rdr["QuantityAvailable"].ToString());
                        lvi.SubItems.Add(rdr["ReOrderLevel"].ToString());
                        lvi.SubItems.Add(rdr["SP"].ToString());
                        lvi.SubItems.Add(rdr["PListID"].ToString());
                        lvi.SubItems.Add(rdr["QuantityMeasure"].ToString());
                        lvi.SubItems.Add(rdr["MenuItemID"].ToString());
                        lstView.Items.Add(lvi);
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }





        private void cboCategory_SelectedValueChanged(object sender, EventArgs e)
        {
            LoadList();
        }

        private void LoadDirectToGridView()
        {
            try
            {
                bool blanks = true;
                decimal qty = 0;
                int k=0;
                string SNO = ""; int CatID=0; int SubCatID=0; string CategoryName = ""; string SubCatName = ""; string MenuDescription = ""; string ProductDesc = ""; string QuantityAvailable = "";
                string ReOrderLevel = ""; string SP = ""; int PListID = 0; string QuantityMeasure = ""; int MenuItemID = 0;

                SqlCommand cmd = new SqlCommand("SELECT dbo.MenuItems.SNo, dbo.ProductCategory.ID, dbo.ProductCategory.CategoryName, dbo.ProductSubCategory.ID AS SubCatID, dbo.ProductSubCategory.SubCatName, dbo.MenuItems.Description AS MenuDescription, dbo.ProductList.ProductDesc, dbo.ProductList.QuantityAvailable, " +
                                 "dbo.ProductList.ReOrderLevel, dbo.MenuItems.SP, dbo.ProductList.ID AS PListID,dbo.MenuItems.QuantityMeasure,dbo.MenuItems.ID as MenuItemID FROM dbo.ProductSubCategory INNER JOIN dbo.ProductList ON dbo.ProductSubCategory.ID = dbo.ProductList.ProductSubCategoryID INNER JOIN dbo.ProductCategory ON dbo.ProductSubCategory.CategoryID = dbo.ProductCategory.ID RIGHT OUTER JOIN " +
                                 "dbo.MenuItems ON dbo.ProductList.ID = dbo.MenuItems.ProductListID Where ((dbo.MenuItems.SNo ='" + txtSearch.Text + "')) ", Program.conn());
                cmd.CommandType = CommandType.Text;
                SqlDataReader rdr = null;
                rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    SNO = rdr[0].ToString();
                    CatID = Convert.ToInt32(rdr[1].ToString());
                    CategoryName = rdr[2].ToString();
                    SubCatID = Convert.ToInt32(rdr[3].ToString());
                    SubCatName = rdr[4].ToString();
                    MenuDescription = rdr[5].ToString();
                    ProductDesc = rdr[6].ToString();
                    QuantityAvailable = rdr[7].ToString();
                    ReOrderLevel = rdr[8].ToString();
                    SP = rdr[9].ToString();
                    PListID = Convert.ToInt32(rdr[10].ToString());
                    QuantityMeasure = rdr[11].ToString();
                    MenuItemID =Convert.ToInt32(rdr[12].ToString());
                    k = k + 1;

                }

                if(k>1)
                {
                    MessageBox.Show("The product selected has more than one menu item. Kindly select the items from the list");                    
                    return;
                    /////remove blank rows

                   
                    
                }

                int rowIndex = this.dataGridView1.Rows.Add();
                var row = this.dataGridView1.Rows[rowIndex];

                if(k>=1)
                {
                    if (Convert.ToDecimal(QuantityAvailable) <= Convert.ToDecimal(ReOrderLevel))
                    {
                        MessageBox.Show("The Available Quantity is less than the limit");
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
                        row.Cells["Column3"].Value = ProductDesc;
                        row.Cells["Column4"].Value = QuantityMeasure;
                        row.Cells["Column5"].Value = SP;
                        row.Cells["Column8"].Value = PListID;
                        row.Cells["Column7"].Value = SubCatID;
                        row.Cells["Column1"].Value = CatID;
                        row.Cells["MenuItemID"].Value = MenuItemID;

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
                                if (rows.Cells[0].Value.ToString().Equals(SNO))
                                {
                                    xxx = true;
                                    qty += Convert.ToDecimal(rows.Cells[2].Value) + Convert.ToDecimal(QuantityMeasure);

                                    if (qty > Convert.ToDecimal(QuantityAvailable))
                                    {
                                        MessageBox.Show("The Available Quantity is less than what you want to sell");
                                        break;
                                    }
                                    rows.Cells[2].Value = qty;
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
                            row.Cells["Column3"].Value = ProductDesc;
                            row.Cells["Column4"].Value = QuantityMeasure;
                            row.Cells["Column5"].Value = SP;
                            row.Cells["Column8"].Value = PListID;
                            row.Cells["Column7"].Value = SubCatID;
                            row.Cells["Column1"].Value = CatID;
                            row.Cells["MenuItemID"].Value = MenuItemID;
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

        private void btnADD_Click(object sender, EventArgs e)
        {
            try
            {
                decimal qty = 0;

                if (lstView.SelectedItems.Count > 0)
                {
                    foreach (ListViewItem item in lstView.SelectedItems)
                    {
                        int rowIndex = this.dataGridView1.Rows.Add();
                        var row = this.dataGridView1.Rows[rowIndex];

                        if (Convert.ToDecimal(item.SubItems[7].Text) <= Convert.ToDecimal(item.SubItems[8].Text))
                        {
                            MessageBox.Show("The Available Quantity is less than the limit");
                            break;
                        }

                        if (dataGridView1.Rows.Count == 1)
                        {
                            row.Cells["Column2"].Value = item.SubItems[0].Text;
                            row.Cells["Column3"].Value = item.SubItems[5].Text;
                            row.Cells["Column4"].Value = item.SubItems[11].Text;
                            row.Cells["Column5"].Value = item.SubItems[9].Text;
                            row.Cells["Column8"].Value = item.SubItems[10].Text;
                            row.Cells["Column7"].Value = item.SubItems[3].Text;
                            row.Cells["Column1"].Value = item.SubItems[1].Text;
                            row.Cells["MenuItemID"].Value = item.SubItems[12].Text;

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
                                    if (rows.Cells[0].Value.ToString().Equals(item.SubItems[0].Text))
                                    {
                                        xxx = true;
                                        qty += Convert.ToDecimal(rows.Cells[2].Value) + Convert.ToDecimal(item.SubItems[11].Text);

                                        if (qty > Convert.ToDecimal(item.SubItems[7].Text))
                                        {
                                            MessageBox.Show("The Available Quantity is less than what you want to sell");
                                            break;
                                        }
                                        rows.Cells[2].Value = qty;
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
                                row.Cells["Column2"].Value = item.SubItems[0].Text;
                                row.Cells["Column3"].Value = item.SubItems[5].Text;
                                row.Cells["Column4"].Value = item.SubItems[11].Text;
                                row.Cells["Column5"].Value = item.SubItems[9].Text;
                                row.Cells["Column8"].Value = item.SubItems[10].Text;
                                row.Cells["Column7"].Value = item.SubItems[3].Text;
                                row.Cells["Column1"].Value = item.SubItems[1].Text;
                                row.Cells["MenuItemID"].Value = item.SubItems[12].Text;
                            }
                        }

                    }
                }
                txtSearch.Text = "";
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

        private void lstView_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                decimal qty = 0;

                if (lstView.SelectedItems.Count > 0)
                {
                    foreach (ListViewItem item in lstView.SelectedItems)
                    {
                        int rowIndex = this.dataGridView1.Rows.Add();
                        var row = this.dataGridView1.Rows[rowIndex];

                        if (Convert.ToDecimal(item.SubItems[7].Text) <= Convert.ToDecimal(item.SubItems[8].Text))
                        {
                            MessageBox.Show("The Available Quantity is less than the limit");
                            break;
                        }

                        if (dataGridView1.Rows.Count == 1)
                        {
                            row.Cells["Column2"].Value = item.SubItems[0].Text;
                            row.Cells["Column3"].Value = item.SubItems[5].Text;
                            row.Cells["Column4"].Value = item.SubItems[11].Text;
                            row.Cells["Column5"].Value = item.SubItems[9].Text;
                            row.Cells["Column8"].Value = item.SubItems[10].Text;
                            row.Cells["Column7"].Value = item.SubItems[3].Text;
                            row.Cells["Column1"].Value = item.SubItems[1].Text;
                            row.Cells["MenuItemID"].Value = item.SubItems[12].Text;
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
                                    if (rows.Cells[0].Value.ToString().Equals(item.SubItems[0].Text))
                                    {
                                        xxx = true;
                                        //qty += Convert.ToInt32(rows.Cells[2].Value) + 1;
                                        qty += Convert.ToDecimal(rows.Cells[2].Value) + Convert.ToDecimal(item.SubItems[11].Text);
                                        if (qty > Convert.ToDecimal(item.SubItems[7].Text))
                                        {
                                            MessageBox.Show("The Available Quantity is less than what you want to sell");
                                            break;
                                        }
                                        rows.Cells[2].Value = qty;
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
                                row.Cells["Column2"].Value = item.SubItems[0].Text;
                                row.Cells["Column3"].Value = item.SubItems[5].Text;
                                row.Cells["Column4"].Value = item.SubItems[11].Text;
                                row.Cells["Column5"].Value = item.SubItems[9].Text;
                                row.Cells["Column8"].Value = item.SubItems[10].Text;
                                row.Cells["Column7"].Value = item.SubItems[3].Text;
                                row.Cells["Column1"].Value = item.SubItems[1].Text;
                                row.Cells["MenuItemID"].Value = item.SubItems[12].Text;
                            }
                        }

                    }
                }
                txtSearch.Text = "";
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

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                double sum = 0;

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
                        row.Cells[dataGridView1.Columns["Column6"].Index].Value = (Convert.ToDouble(row.Cells[dataGridView1.Columns["Column4"].Index].Value)) * (Convert.ToDouble(row.Cells[dataGridView1.Columns["Column5"].Index].Value));
                    }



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

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 2) // 1 should be your column index
                {
                    decimal i;

                    if (!decimal.TryParse(Convert.ToString(e.FormattedValue), out i))
                    {
                        e.Cancel = true;
                        MessageBox.Show("please enter numeric or decimal");
                        return;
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

        private void txtCustomerTotals_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double change = 0;
                if (string.IsNullOrEmpty(txtTotals.Text))
                {
                    MessageBox.Show("Customer Amount can not be empty");
                    return;
                }

                if (txtCustomerTotals.Text != "")
                {
                    change = Convert.ToDouble(txtCustomerTotals.Text) - Convert.ToDouble(txtTotals.Text);
                    if (change <= 0)
                    {
                        change = 0;
                    }
                }
                else
                {
                    change = 0;
                }

                txtchange.Text = Convert.ToString(change);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void txtTotals_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double change = 0;

                if (dataGridView1.Rows.Count > 1)
                {
                    if (string.IsNullOrEmpty(txtTotals.Text))
                    {
                        MessageBox.Show("Amount Tendered can not be empty");
                        return;
                    }
                }


                if (txtCustomerTotals.Text != "")
                {
                    change = Convert.ToDouble(txtCustomerTotals.Text) - Convert.ToDouble(txtTotals.Text);
                    if (change <= 0)
                    {
                        change = 0;
                    }
                }
                else
                {
                    change = 0;
                }

                txtchange.Text = Convert.ToString(change);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            try
            {
                decimal totalPaid = 0;
                string RecNo = "";
                if (string.IsNullOrEmpty(txtTotals.Text))
                {
                    MessageBox.Show("Tendered amount is required. Unable to pay");
                    return;
                }
                if (string.IsNullOrEmpty(txtCustomerTotals.Text))
                {
                    MessageBox.Show("Amount from the customer is required. Unable to pay");
                    return;
                }

                if (chkPaid.Checked==false)
                {
                    if (Convert.ToDouble(txtTotals.Text) > Convert.ToDouble(txtCustomerTotals.Text))
                    {
                        MessageBox.Show("Put the correct Amount from the customer. Unable to pay");
                        return;
                    }
                }
                

                if (chkPaid.Checked==true)
                {
                    if (Convert.ToDouble(txtCustomerTotals.Text) >= Convert.ToDouble(txtTotals.Text))
                    {
                        MessageBox.Show("I thought the customer has not paid fully. Kindly, look at Not paid status");
                        return;
                    }
                   
                    if(string.IsNullOrEmpty(txtCustomer.Text))
                    {
                        MessageBox.Show("Customer Details required");
                        return;
                    }
                   
                }


                if (chkPaid.Checked == true)
                {
                    totalPaid = Convert.ToDecimal(txtCustomerTotals.Text);
                }

                else
                {
                    totalPaid = Convert.ToDecimal(txtTotals.Text);
                }

                SqlCommand cmd4 = new SqlCommand("NEXTNO", Program.conn());
                cmd4.CommandType = CommandType.StoredProcedure;
                cmd4.ExecuteNonQuery();

                SqlCommand cmd3 = new SqlCommand("select serialno from serialno", Program.conn());
                cmd3.CommandType = CommandType.Text;
                SqlDataReader dr3 = cmd3.ExecuteReader();
                while (dr3.Read())
                {
                    RecNo = dr3[0].ToString();
                }

                if (MessageBox.Show("Are you sure you want to make a sale worth " + txtTotals.Text + " Shillings ?", "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string quantity = "";
                        SqlCommand cmd = new SqlCommand("select QuantityAvailable  from ProductList where SerialNo='" + row.Cells[dataGridView1.Columns["Column2"].Index].Value + "'", Program.conn());
                        cmd.CommandType = CommandType.Text;
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            quantity = dr[0].ToString();
                            if (Convert.ToDouble(row.Cells[dataGridView1.Columns["Column4"].Index].Value) > Convert.ToDouble(quantity))
                            {
                                MessageBox.Show("The quantity for " + row.Cells[dataGridView1.Columns["Column3"].Index].Value + "   you want to sell is more than available quantity");
                                return;
                            }
                            else
                            {

                                if (ID == "0")
                                {
                                    double qt = 0;
                                    qt = Convert.ToDouble(quantity) - Convert.ToDouble(row.Cells[dataGridView1.Columns["Column4"].Index].Value);
                                    SqlCommand cmd1 = new SqlCommand("Insert into sales(PListID,SNO,CatID,SubCatID,QuantitySold,UnitPrice,TotalPrice,SoldBy,Modified,DateSold,SalesNo,Customer,MenuItemID,NotPaidStatus,TotalAmountPaid) values( '" + row.Cells[dataGridView1.Columns["Column8"].Index].Value + "', '" + row.Cells[dataGridView1.Columns["Column2"].Index].Value + "','" + row.Cells[dataGridView1.Columns["Column1"].Index].Value + "','" + row.Cells[dataGridView1.Columns["Column7"].Index].Value + "','" + row.Cells[dataGridView1.Columns["Column4"].Index].Value + "','" + row.Cells[dataGridView1.Columns["Column5"].Index].Value + "','" + row.Cells[dataGridView1.Columns["Column6"].Index].Value + "', '" + Program.username + "','" + Program.username + "','" + DateTime.Today.ToString("MM-dd-yyyy") + "', '" + RecNo + "', '" + txtCustomer.Text + "', '" + row.Cells[dataGridView1.Columns["MenuItemID"].Index].Value + "','" + chkPaid.Checked + "', '" + totalPaid + "')", Program.conn());
                                    cmd1.CommandType = CommandType.Text;
                                    cmd1.ExecuteNonQuery();

                                    SqlCommand cmd2 = new SqlCommand("update ProductList set QuantityAvailable='" + qt + "' where SerialNo='" + row.Cells[dataGridView1.Columns["Column2"].Index].Value + "'", Program.conn());
                                    cmd2.CommandType = CommandType.Text;
                                    cmd2.ExecuteNonQuery();
                                    LoadList();
                                    ID = "0";
                                }

                            }

                        }




                    }
                    
                    dataGridView1.Rows.Clear();
                    dataGridView1.Refresh();
                    txtchange.Text = "";
                    txtCustomerTotals.Text = "";
                    txtTotals.Text = "";
                    RecNo = "";
                    txtCustomer.Text = "";
                    MessageBox.Show("Sale Completed successful","Sale");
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            //txtSearch.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SalesCreditsReport frm = new SalesCreditsReport();
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Reports frm = new Reports();
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            PayCredits frm = new PayCredits();
            frm.Show();
        }

        private void lstView_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {

            e.Cancel = true;
            e.NewWidth = lstView.Columns[e.ColumnIndex].Width;
        }

       
       
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboCategory.SelectedIndex = -1;
                LoadListSearch();
                LoadDirectToGridView();
            }
            else
            {
                cboCategory.SelectedIndex = -1;
                LoadListSearch();
                LoadDirectToGridView();
            }
        }



    }
}
