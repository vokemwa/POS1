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
    public partial class frmMain : Form
    {
        private int childFormNumber = 0;

        public frmMain()
        {
            InitializeComponent();
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        } 

       private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void editMenu_Click(object sender, EventArgs e)
        {

        }

        private void viewMenu_Click(object sender, EventArgs e)
        {
           
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Users frm = new Users();
            frm.ShowDialog();
        }

        private void categoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductCategory frm = new ProductCategory();
            frm.ShowDialog();
        }

        private void subCategoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void productListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductSetUP frm = new ProductSetUP();
            frm.ShowDialog();
        }

        private void suppliersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Suppliers frm = new Suppliers();
            frm.ShowDialog();
        }

        private void purchasesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPurchases frm = new frmPurchases();
            frm.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            InventoryLimits frm4 = new InventoryLimits();
            frm4.Close();
            if (Program.Category=="User")
            {
                //fileMenu.Visible = false;
                //viewMenu.Visible = false;
                toolsMenu.Visible = true;
                purchasesReportToolStripMenuItem.Visible = false;
                loginSummaryReportToolStripMenuItem.Visible = false;               
                profitLossReportToolStripMenuItem.Visible = false;
                toolStripMenuItem2.Visible = false;
                label2.Visible = false;
                btnusers.Visible = false;
                label3.Visible = false;
                btnCategories.Visible = false;
                label4.Visible = false;
                btnProductList.Visible = false;
                label7.Visible = false;
                btnPurchases.Visible = false;
                label9.Visible = false;
                btnSuppliers.Visible = false;
                label10.Visible = false;
                btnExpenses.Visible = false;
                label15.Visible = false;
                button3.Visible = false;
                activityLogReportToolStripMenuItem.Visible = false;
                label14.Visible = false;
                button2.Visible = false;
            }
            else
            {
                toolsMenu.Visible = true;
            }

            toolStripStatusLabel1.Text = Program.userFullNames;
        }

        private void toolStripStatusLabel_Click(object sender, EventArgs e)
        {

        }

        private void statusStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolsMenu_Click(object sender, EventArgs e)
        {

        }

        private void salesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reports frm = new Reports();
            frm.ShowDialog();
        }

        private void purchasesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PurchaseReport frm = new PurchaseReport();
            frm.ShowDialog();
        }

        private void expensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Expenses frm = new Expenses();
            frm.ShowDialog();
        }

        private void helpMenu_Click(object sender, EventArgs e)
        {
            //this.Close();
            DateTime now = DateTime.Now;
            SqlCommand cmd5 = new SqlCommand("[TimeLogins]", Program.conn());
            cmd5.CommandType = CommandType.StoredProcedure;
            cmd5.Parameters.AddWithValue("@UserName", Program.username);
            cmd5.Parameters.AddWithValue("@ActivityDate", DateTime.Now);
            cmd5.Parameters.AddWithValue("@Timings", DateTime.Now.ToString("hh:mm tt"));
            cmd5.Parameters.AddWithValue("@Descriptions", "Time Logged Out");
            cmd5.ExecuteNonQuery();
            Application.Exit();
        }

       

        private void pAYEOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PayCredits frm = new PayCredits();
            frm.ShowDialog();
        }

        private void sALESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sales1 frm = new Sales1();
            frm.ShowDialog();
        }

        private void unPaidSalesOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SalesCreditsReport frm = new SalesCreditsReport();
            frm.ShowDialog();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Suppliers frm = new Suppliers();
            frm.ShowDialog();
        }

        private void btnusers_Click(object sender, EventArgs e)
        {
            Users frm = new Users();
            frm.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnPurchases_Click(object sender, EventArgs e)
        {
            frmPurchases frm = new frmPurchases();
            frm.ShowDialog();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            ProductCategory frm = new ProductCategory();
            frm.ShowDialog();
        }

       

        private void btnProductList_Click(object sender, EventArgs e)
        {
            //ProductSetUP frm = new ProductSetUP();
            //frm.ShowDialog();

            ProductSetUps frm = new ProductSetUps();
            frm.ShowDialog();
        }

       

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            Expenses frm = new Expenses();
            frm.ShowDialog();
        }

        private void btnSalesOrders_Click(object sender, EventArgs e)
        {
            Sales1 frm = new Sales1();
            frm.ShowDialog();
        }

        private void btnUnpaidSalesOrders_Click(object sender, EventArgs e)
        {
            PayCredits frm = new PayCredits();
            frm.ShowDialog();
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            Reports frm = new Reports();
            frm.ShowDialog();
        }

        private void btnPurchaseReport_Click(object sender, EventArgs e)
        {
            PurchaseReport frm = new PurchaseReport();
            frm.ShowDialog();
        }

        private void btnUnpaidSalesOrdersReport_Click(object sender, EventArgs e)
        {
            SalesCreditsReport frm = new SalesCreditsReport();
            frm.ShowDialog();
        }      

        private void btnEditSale_Click(object sender, EventArgs e)
        {
            frmEditSale frm = new frmEditSale();
            frm.ShowDialog();
        }

        private void sales1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sales1 frm = new Sales1();
            frm.ShowDialog();
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void purchases1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void fileMenu_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void btnExpensesReport_Click(object sender, EventArgs e)
        {
            ExpensesReport frm = new ExpensesReport();
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 xx = new Form2();
            xx.ShowDialog();
        }

        private void label13_Click_1(object sender, EventArgs e)
        {

        }

        private void btnLoginSummary_Click(object sender, EventArgs e)
        {
            LoginSummary frm = new LoginSummary();
            frm.ShowDialog();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            frmstockAdjustment frm = new frmstockAdjustment();
            frm.ShowDialog();
        }

        private void btnRefill_Click(object sender, EventArgs e)
        {
            InventoryLimits frm = new InventoryLimits();
            frm.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if(MessageBox.Show("This screen is used to sale items at wholesale price ONLY!. Do you want to PROCEED?", "Wholesale", MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes)
            {
                Wholesale frm = new Wholesale();
                frm.ShowDialog();
            }
            else
            {
                return;
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProductSetUps frm = new ProductSetUps();
            frm.ShowDialog();
        }

        private void expensesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExpensesReport frm = new ExpensesReport();
            frm.ShowDialog();
        }

        private void inventoryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStockControl frm = new frmStockControl();
            frm.ShowDialog();
        }

        private void loginSummaryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginSummary frm = new LoginSummary();
            frm.ShowDialog();
        }

        private void profitLossReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Profit frm = new Profit();
            frm.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ItemsToRefill frm = new ItemsToRefill();
            frm.ShowDialog();
            
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Salesandpurchases frm = new Salesandpurchases();
            frm.ShowDialog();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            inventoryLimts frm = new inventoryLimts();
            frm.ShowDialog();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmstockAdjustment frm = new frmstockAdjustment();
            frm.ShowDialog();
        }

        private void activityLogReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmActivityLogs frm = new frmActivityLogs();
            frm.ShowDialog();
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Customer frm = new Customer();
            frm.ShowDialog();
        }

        private void printReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintReceipts frm = new PrintReceipts();
            frm.ShowDialog();
        }

        private void salesForecastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SalesForecast frm = new SalesForecast();
            frm.ShowDialog();
        }

        private void companyInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CompanyInfo frm = new CompanyInfo();
            frm.ShowDialog();
        }

        private void stockAdjustmentReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StockAdjustmentReport frm = new StockAdjustmentReport();
            frm.ShowDialog();
        }
    }
}
