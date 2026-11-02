using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ELITEPASS_LOUNGE
{
    public partial class DashBoard : Form
    {
        private string loggedInUserName;


        public DashBoard(string userName)
        {
            InitializeComponent();

            loggedInUserName = userName;

            labelAdm.Text = "Welcome, " + loggedInUserName;
        }
        public DashBoard()
        {
            InitializeComponent();

            labelAdm.Text = "Welcome, Admin";
        }


      

        private void DashBoard_Load(object sender, EventArgs e)
        {
            LoadTodayStatistics();

        }
        private void LoadTodayStatistics()
        {
            try
            {
                if (DBConnection.con.State == System.Data.ConnectionState.Closed)
                {
                    DBConnection.con.Open();
                }

                string query = @"
                    SELECT
                        COUNT(*) AS TotalOrders,
                        ISNULL(SUM(TotalAmount), 0) AS TotalRevenue
                    FROM Orders
                    WHERE CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)
                ";

                SqlCommand cmd = new SqlCommand(query, DBConnection.con);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int orders = Convert.ToInt32(reader["TotalOrders"]);

                    decimal revenue =
                        Convert.ToDecimal(reader["TotalRevenue"]);

                    lblTodayOrders.Text =
                        "Today's Orders: " + orders;

                    lblTodayRevenue.Text =
                        "Today's Revenue: $" +
                        revenue.ToString("0.00");
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading today's statistics.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (DBConnection.con.State ==
                    System.Data.ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }
            }
        }


        private void btnManageMenu_Click(object sender, EventArgs e)
        {
            Menu MenuForm = new Menu();
            MenuForm.Show();
            this.Hide();


        }

        private void btnManageMembers_Click(object sender, EventArgs e)
        {
            VIPMember VIPform = new VIPMember();
            VIPform.Show();
            this.Hide();
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            Billing billingForm = new Billing();
            billingForm.Show();
            this.Hide();
        }

        private void btnOrderHistory_Click(object sender, EventArgs e)
        {
            OrderHistory orderhistoryForm = new OrderHistory();
            orderhistoryForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
