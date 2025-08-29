using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P.O.S
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new login());
        }
        public static string username = "Admin";
        public static string userFullNames = "Administrator";
        public static string Category = "Admin";
        public static double sum = 0;
        public static bool Unpaid = false;
        public static decimal TotalPaid = 0;
        public static double txttotals = 0;
        public static double change = 0;
        public static double CustomerTotals = 0;
        public static double totalsForUnpaid = 0;
        public static SqlConnection conn()
        {
            SqlConnection cn = new SqlConnection();

            cn.ConnectionString = Properties.Settings.Default.Constring;
            if (cn.State == ConnectionState.Closed)
            {
                cn.Open();
            }

            return cn;
        }
    }
}
