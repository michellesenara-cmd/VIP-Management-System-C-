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

namespace ELITEPASS_LOUNGE
{
    public partial class OrderHistory : Form
    {
        public OrderHistory()
        {
            InitializeComponent();
        }

        private void OrderHistory_Load(object sender, EventArgs e)
        {
            try
            {
                SetupComboBox();
                LoadAllOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading Order History:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void SetupComboBox()
        {
            cmbSearch.Items.Clear();

            cmbSearch.Items.Add("All Orders");

            LoadSearchValues();

            if (cmbSearch.Items.Count > 0)
            {
                cmbSearch.SelectedIndex = 0;
            }
        }

        
        private void LoadSearchValues()
        {
            try
            {
                if (DBConnection.con.State == ConnectionState.Closed)
                {
                    DBConnection.con.Open();
                }

                string query = @"
                    SELECT OrderID, OrderDate
                    FROM ORDERS
                    ORDER BY OrderDate DESC, OrderID DESC";

                using (SqlCommand cmd =
                    new SqlCommand(query, DBConnection.con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int orderID =
                                Convert.ToInt32(reader["OrderID"]);

                            string orderDate = "";

                            if (reader["OrderDate"] != DBNull.Value)
                            {
                                orderDate =
                                    Convert.ToDateTime(
                                        reader["OrderDate"])
                                    .ToString("yyyy-MM-dd");
                            }

                            cmbSearch.Items.Add(
                                "Order ID: " +
                                orderID +
                                " | Date: " +
                                orderDate);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading orders into search box:\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }
            }
        }

      

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSearch.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Please select an order.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // ALL ORDERS
                if (cmbSearch.SelectedIndex == 0)
                {
                    LoadAllOrders();
                    return;
                }

                string selectedValue =
                    cmbSearch.SelectedItem.ToString();

               
                string idPart =
                    selectedValue.Split('|')[0];

                idPart =
                    idPart.Replace("Order ID:", "").Trim();

                int orderID;

                if (!int.TryParse(idPart, out orderID))
                {
                    MessageBox.Show(
                        "Invalid Order ID.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                SearchOrder(orderID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Search error:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        

        private void LoadAllOrders()
        {
            try
            {
                if (DBConnection.con.State ==
                    ConnectionState.Closed)
                {
                    DBConnection.con.Open();
                }

                string query = @"
                    SELECT
                        o.OrderID AS [Order ID],
                        o.OrderDate AS [Date],
                        ISNULL(v.MemberName, 'Walk-in') AS [Member],
                        o.TotalAmount AS [Total]
                    FROM ORDERS o
                    LEFT JOIN VIPMEMBER v
                        ON o.MemberID = v.MemberID
                    ORDER BY
                        o.OrderDate DESC,
                        o.OrderID DESC";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        DBConnection.con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvOrders.DataSource = dt;
                }

                FormatOrdersGrid();

                // Clear second grid
                dgvOrderItems.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading orders:\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }
            }
        }


        private void SearchOrder(int orderID)
        {
            try
            {
                if (DBConnection.con.State ==
                    ConnectionState.Closed)
                {
                    DBConnection.con.Open();
                }

                string query = @"
                    SELECT
                        o.OrderID AS [Order ID],
                        o.OrderDate AS [Date],
                        ISNULL(v.MemberName, 'Walk-in') AS [Member],
                        o.TotalAmount AS [Total]
                    FROM ORDERS o
                    LEFT JOIN VIPMEMBER v
                        ON o.MemberID = v.MemberID
                    WHERE o.OrderID = @OrderID";

                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con))
                {
                    cmd.Parameters.Add(
                        "@OrderID",
                        SqlDbType.Int).Value = orderID;

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dgvOrders.DataSource = dt;
                    }
                }

                FormatOrdersGrid();

                if (dgvOrders.Rows.Count == 0)
                {
                    dgvOrderItems.DataSource = null;

                    MessageBox.Show(
                        "Order ID " +
                        orderID +
                        " was not found.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                
                LoadOrderItems(orderID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching order:\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }
            }
        }

       

        private void dgvOrders_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                if (!dgvOrders.Columns.Contains("Order ID"))
                {
                    return;
                }

                object value =
                    dgvOrders.Rows[e.RowIndex]
                    .Cells["Order ID"]
                    .Value;

                if (value == null ||
                    value == DBNull.Value)
                {
                    return;
                }

                int orderID =
                    Convert.ToInt32(value);

                LoadOrderItems(orderID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading order items:\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        

        private void LoadOrderItems(int orderID)
        {
            try
            {
                if (DBConnection.con.State ==
                    ConnectionState.Closed)
                {
                    DBConnection.con.Open();
                }

                string query = @"
                    SELECT
                        m.ItemName AS [Item],
                        oi.Quantity AS [Qty],
                        oi.UnitPrice AS [Unit Price],
                        oi.LineTotal AS [Line Total]
                    FROM ORDERITEMS oi
                    INNER JOIN MENUITEMS m
                        ON oi.ItemID = m.ItemID
                    WHERE oi.OrderID = @OrderID
                    ORDER BY oi.OrderItemID";

                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con))
                {
                    cmd.Parameters.Add(
                        "@OrderID",
                        SqlDbType.Int).Value = orderID;

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dgvOrderItems.DataSource = dt;
                    }
                }

                FormatOrderItemsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading order items:\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }
            }
        }

       

        private void FormatOrdersGrid()
        {
            if (dgvOrders.Columns.Count == 0)
            {
                return;
            }

            dgvOrders.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrders.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrders.MultiSelect = false;

            dgvOrders.ReadOnly = true;

            dgvOrders.AllowUserToAddRows = false;

            dgvOrders.AllowUserToDeleteRows = false;

            dgvOrders.RowHeadersVisible = false;

            if (dgvOrders.Columns.Contains("Order ID"))
            {
                dgvOrders.Columns["Order ID"].FillWeight = 20;
            }

            if (dgvOrders.Columns.Contains("Date"))
            {
                dgvOrders.Columns["Date"].FillWeight = 25;

                dgvOrders.Columns["Date"]
                    .DefaultCellStyle.Format =
                    "yyyy-MM-dd";
            }

            if (dgvOrders.Columns.Contains("Member"))
            {
                dgvOrders.Columns["Member"].FillWeight = 30;
            }

            if (dgvOrders.Columns.Contains("Total"))
            {
                dgvOrders.Columns["Total"].FillWeight = 25;

                dgvOrders.Columns["Total"]
                    .DefaultCellStyle.Format =
                    "0.00";
            }
        }

        

        private void FormatOrderItemsGrid()
        {
            if (dgvOrderItems.Columns.Count == 0)
            {
                return;
            }

            dgvOrderItems.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrderItems.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrderItems.MultiSelect = false;

            dgvOrderItems.ReadOnly = true;

            dgvOrderItems.AllowUserToAddRows = false;

            dgvOrderItems.AllowUserToDeleteRows = false;

            dgvOrderItems.RowHeadersVisible = false;

            if (dgvOrderItems.Columns.Contains("Item"))
            {
                dgvOrderItems.Columns["Item"].FillWeight = 40;
            }

            if (dgvOrderItems.Columns.Contains("Qty"))
            {
                dgvOrderItems.Columns["Qty"].FillWeight = 15;
            }

            if (dgvOrderItems.Columns.Contains("Unit Price"))
            {
                dgvOrderItems.Columns["Unit Price"].FillWeight = 20;

                dgvOrderItems.Columns["Unit Price"]
                    .DefaultCellStyle.Format =
                    "0.00";
            }

            if (dgvOrderItems.Columns.Contains("Line Total"))
            {
                dgvOrderItems.Columns["Line Total"].FillWeight = 25;

                dgvOrderItems.Columns["Line Total"]
                    .DefaultCellStyle.Format =
                    "0.00";
            }
        }

        private void btndashBoard_Click(object sender, EventArgs e)
        {
            DashBoard dashboardForm = new DashBoard();
            dashboardForm.Show();
            this.Hide();
        }
    }
}