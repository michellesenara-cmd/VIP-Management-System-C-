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
    public partial class Billing : Form
    {
      
        private DataTable orderTable = new DataTable();

        private float subTotal = 0;
        private float discountAmount = 0;
        private float totalAmount = 0;
        public Billing()
        {
            InitializeComponent();

            
            LoadVIPMembers();
            LoadMenuItems();

        
            SetupOrderTable();

           
            UpdateTotals();

            cmbVIPMember.SelectedIndex = -1;
            cmbMenuItem.SelectedIndex = -1;
        }

        private void Billing_Load(object sender, EventArgs e)
        {
            LoadVIPMembers();
            LoadMenuItems();
        }
        private void SetupOrderTable()
        {
            orderTable.Columns.Add(
                "ItemID",
                typeof(int));

            orderTable.Columns.Add(
                "Item Name",
                typeof(string));

            orderTable.Columns.Add(
                "Unit Price",
                typeof(float));

            orderTable.Columns.Add(
                "Quantity",
                typeof(int));

            orderTable.Columns.Add(
                "Total",
                typeof(float));


            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.DataSource = orderTable;
        }
        private void LoadVIPMembers()
        {
            try
            {
                string query = @"
                    SELECT
                        MemberID,
                        MemberName
                    FROM VIPMEMBER
                    ORDER BY MemberName ASC";


                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        DBConnection.con);


                DataTable dt =
                    new DataTable();


                da.Fill(dt);


                cmbVIPMember.DataSource = null;

                cmbVIPMember.DisplayMember =
                    "MemberName";

                cmbVIPMember.ValueMember =
                    "MemberID";

                cmbVIPMember.DataSource = dt;

                cmbVIPMember.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading VIP members.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void LoadMenuItems()
        {
            try
            {
                string query = @"
                    SELECT
                        ItemID,
                        ItemName,
                        UnitPrice
                    FROM MENUITEMS
                    ORDER BY ItemName ASC";


                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        DBConnection.con);


                DataTable dt =
                    new DataTable();


                da.Fill(dt);


                cmbMenuItem.DataSource = null;

                cmbMenuItem.DisplayMember =
                    "ItemName";

                cmbMenuItem.ValueMember =
                    "ItemID";

                cmbMenuItem.DataSource = dt;

                cmbMenuItem.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading menu items.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAddToOrder_Click(object sender, EventArgs e)
        {
           
            if (cmbVIPMember.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a VIP member.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbVIPMember.Focus();

                return;
            }


         
            if (cmbMenuItem.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a menu item.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbMenuItem.Focus();

                return;
            }


      
            int quantity;

            if (!int.TryParse(
                txtQty.Text.Trim(),
                out quantity))
            {
                MessageBox.Show(
                    "Please enter a valid quantity.",
                    "Invalid Quantity",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtQty.Focus();

                return;
            }


            if (quantity <= 0)
            {
                MessageBox.Show(
                    "Quantity must be greater than zero.",
                    "Invalid Quantity",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtQty.Focus();

                return;
            }


            try
            {
               
                int itemID =
                    Convert.ToInt32(
                        cmbMenuItem.SelectedValue);


                string itemName =
                    cmbMenuItem.Text;


           
                float unitPrice = GetItemPrice(itemID);


                if (unitPrice < 0)
                {
                    MessageBox.Show(
                        "Menu item price could not be found.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }


        
                float itemTotal =
                    unitPrice * quantity;


                bool itemExists = false;


                foreach (DataRow row in orderTable.Rows)
                {
                    int existingItemID =
                        Convert.ToInt32(
                            row["ItemID"]);


                    if (existingItemID == itemID)
                    {
                        int existingQuantity =
                            Convert.ToInt32(
                                row["Quantity"]);


                        int newQuantity =
                            existingQuantity + quantity;


                        row["Quantity"] =
                            newQuantity;


                        row["Total"] =
                            unitPrice * newQuantity;


                        itemExists = true;

                        break;
                    }
                }


                if (!itemExists)
                {
                    orderTable.Rows.Add(
                        itemID,
                        itemName,
                        unitPrice,
                        quantity,
                        itemTotal);
                }


        
                dataGridView1.DataSource = null;

                dataGridView1.DataSource =
                    orderTable;


        
                CalculateSubTotal();

               
                cmbMenuItem.SelectedIndex = -1;

                txtQty.Clear();

                cmbMenuItem.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding item to order.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


       
        // GET MENU ITEM PRICE


        private float GetItemPrice(int itemID)
        {
            float price = -1;


            try
            {
                string query = @"
                    SELECT UnitPrice
                    FROM MENUITEMS
                    WHERE ItemID = @ItemID";


                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con);


                cmd.Parameters.AddWithValue(
                    "@ItemID",
                    itemID);


                DBConnection.con.Open();


                object result =
                    cmd.ExecuteScalar();


                DBConnection.con.Close();


                if (result != null &&
                    result != DBNull.Value)
                {
                    price =
                        Convert.ToSingle(result);
                }
            }
            catch
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }
            }


            return price;
        }


       
        // CALCULATE SUBTOTAL
     

        private void CalculateSubTotal()
        {
            subTotal = 0;


            foreach (DataRow row in orderTable.Rows)
            {
                subTotal +=
                    Convert.ToSingle(
                        row["Total"]);
            }


            CalculateDiscount();

            UpdateTotals();
        }


       
        // CALCULATE DISCOUNT
       

        private void CalculateDiscount()
        {
            

            discountAmount =
                subTotal * 0.10f;


            totalAmount =
                subTotal - discountAmount;
        }


        
       

        private void UpdateTotals()
        {
            totalAmount =
                subTotal - discountAmount;


            lblSubTotal.Text =
                "SubTotal: Rs. " +
                subTotal.ToString("0.00");


            lblDiscount.Text =
                "Discount: Rs. " +
                discountAmount.ToString("0.00");


            lblTotal.Text =
                "Total: Rs. " +
                totalAmount.ToString("0.00");
        }

        private void btnRemoveSelectedItems_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select an item to remove.",
                    "Select Item",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            int rowIndex =
                dataGridView1.CurrentRow.Index;


            if (rowIndex < 0 ||
                rowIndex >= orderTable.Rows.Count)
            {
                return;
            }


            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to remove this item?",
                    "Remove Item",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);


            if (result == DialogResult.Yes)
            {
                orderTable.Rows.RemoveAt(
                    rowIndex);


                CalculateSubTotal();


                dataGridView1.ClearSelection();
            }
        }



        private int GetNextOrderID()
        {
            int orderID = 1;


            try
            {
                string query = @"
                    SELECT ISNULL(
                        MAX(OrderID), 0
                    ) + 1
                    FROM ORDERS";


                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con);


                DBConnection.con.Open();


                orderID =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());


                DBConnection.con.Close();
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }


                MessageBox.Show(
                    "Error generating Order ID.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }


            return orderID;
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            if (cmbVIPMember.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a VIP member.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // Check order
            if (orderTable.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Please add at least one item to the order.",
                    "Empty Order",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            try
            {
                
                int orderID =
                    GetNextOrderID();


               
                int memberID =
                    Convert.ToInt32(
                        cmbVIPMember.SelectedValue);


                string query = @"
                    INSERT INTO ORDERS
                    (
                        OrderID,
                        OrderDate,
                        MemberID,
                        SubTotal,
                        DiscountAmount,
                        TotalAmount
                    )
                    VALUES
                    (
                        @OrderID,
                        @OrderDate,
                        @MemberID,
                        @SubTotal,
                        @DiscountAmount,
                        @TotalAmount
                    )";


                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con);


                cmd.Parameters.AddWithValue(
                    "@OrderID",
                    orderID);


                cmd.Parameters.AddWithValue(
                    "@OrderDate",
                    DateTime.Today);


                cmd.Parameters.AddWithValue(
                    "@MemberID",
                    memberID);


                cmd.Parameters.AddWithValue(
                    "@SubTotal",
                    subTotal);


                cmd.Parameters.AddWithValue(
                    "@DiscountAmount",
                    discountAmount);


                cmd.Parameters.AddWithValue(
                    "@TotalAmount",
                    totalAmount);


                DBConnection.con.Open();


                cmd.ExecuteNonQuery();


                DBConnection.con.Close();


                MessageBox.Show(
                    "Sale completed successfully!\n\n" +
                    "Order ID: " +
                    orderID +
                    "\nTotal Amount: Rs. " +
                    totalAmount.ToString("0.00"),
                    "Sale Completed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);


                // Start new order
                ClearOrder();
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }


                MessageBox.Show(
                    "Error completing sale.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelNewOrder_Click(object sender, EventArgs e)
        {
            if (orderTable.Rows.Count > 0)
            {
                DialogResult result =
                    MessageBox.Show(
                        "Are you sure you want to cancel this order?",
                        "Cancel Order",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);


                if (result != DialogResult.Yes)
                {
                    return;
                }
            }


            ClearOrder();
        }
        private void ClearOrder()
        {
            orderTable.Rows.Clear();


            cmbVIPMember.SelectedIndex = -1;

            cmbMenuItem.SelectedIndex = -1;

            txtQty.Clear();


            subTotal = 0;

            discountAmount = 0;

            totalAmount = 0;


            UpdateTotals();


            dataGridView1.ClearSelection();


            cmbVIPMember.Focus();
        }

        private void btndashBoard_Click(object sender, EventArgs e)
        {
            DashBoard dashboardForm = new DashBoard();
            dashboardForm.Show();
            this.Hide();
        }
    }
}
    



