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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();

            // Category ComboBox
            cmbCategory.Items.Clear();

            cmbCategory.Items.Add("Meal");
            cmbCategory.Items.Add("Food");
            cmbCategory.Items.Add("Beverages");

            cmbCategory.SelectedIndex = -1;


            LoadCategories();

            // Load Menu Items
            LoadMenuItems();
            LoadCategoryComboBox();

        }


        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void Menu_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadMenuItems();

        }
        private void LoadCategories()
        {
            try
            {
                string query = @"
                    SELECT
                        CategoryID,
                        CategoryName,
                        [Description ] AS Description
                    FROM CATEGORY
                    ORDER BY CategoryID ASC";

                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        DBConnection.con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = true;

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading categories.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // ADD CATEGORY

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Check category
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbCategory.Focus();
                return;
            }


            // Get selected category
            string categoryName =
                cmbCategory.SelectedItem.ToString();


            try
            {

                // CHECK IF CATEGORY ALREADY EXISTS

                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM CATEGORY
                    WHERE CategoryName = @CategoryName";


                SqlCommand checkCommand =
                    new SqlCommand(
                        checkQuery,
                        DBConnection.con);


                checkCommand.Parameters.AddWithValue(
                    "@CategoryName",
                    categoryName);


                DBConnection.con.Open();


                int exists =
                    Convert.ToInt32(
                        checkCommand.ExecuteScalar());


                DBConnection.con.Close();


                if (exists > 0)
                {
                    MessageBox.Show(
                        "This category already exists.",
                        "Duplicate Category",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    cmbCategory.Focus();
                    return;
                }


                string query = @"
                    INSERT INTO CATEGORY
                    (
                        CategoryName,
                        [Description ]
                    )
                    VALUES
                    (
                        @CategoryName,
                        @Description
                    )";


                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con);


                cmd.Parameters.AddWithValue(
                    "@CategoryName",
                    categoryName);


                cmd.Parameters.AddWithValue(
                    "@Description",
                    txtDescription.Text.Trim());


                DBConnection.con.Open();


                cmd.ExecuteNonQuery();


                DBConnection.con.Close();


                MessageBox.Show(
                    "Category added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);


                // Refresh table
                LoadCategories();

                // Clear fields
                ClearCategoryFields();
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }


                MessageBox.Show(
                    "Error adding category.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        // UPDATE CATEGORY


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Make sure a row is selected
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a category from the table.",
                    "Select Category",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // Make sure the selected row has a CategoryID
            if (dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show(
                    "Invalid category selection.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            int categoryID =
                Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells[0].Value);


            // Check category
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbCategory.Focus();
                return;
            }


            string categoryName =
                cmbCategory.SelectedItem.ToString();


            try
            {
                string query = @"
                    UPDATE CATEGORY
                    SET
                        CategoryName = @CategoryName,
                        [Description ] = @Description
                    WHERE CategoryID = @CategoryID";


                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con);


                cmd.Parameters.AddWithValue(
                    "@CategoryName",
                    categoryName);


                cmd.Parameters.AddWithValue(
                    "@Description",
                    txtDescription.Text.Trim());


                cmd.Parameters.AddWithValue(
                    "@CategoryID",
                    categoryID);


                DBConnection.con.Open();


                int rows =
                    cmd.ExecuteNonQuery();


                DBConnection.con.Close();


                if (rows > 0)
                {
                    MessageBox.Show(
                        "Category updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);


                    LoadCategories();

                    ClearCategoryFields();
                }
                else
                {
                    MessageBox.Show(
                        "Category was not found.",
                        "Update",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }


                MessageBox.Show(
                    "Error updating category.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // DELETE CATEGORY

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Make sure a row is selected
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a category from the table.",
                    "Select Category",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // Get CategoryID from selected DataGridView row
            int categoryID =
                Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells[0].Value);


            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to delete this category?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);


            if (result != DialogResult.Yes)
            {
                return;
            }


            try
            {
                string query = @"
                    DELETE FROM CATEGORY
                    WHERE CategoryID = @CategoryID";


                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con);


                cmd.Parameters.AddWithValue(
                    "@CategoryID",
                    categoryID);


                DBConnection.con.Open();


                int rows =
                    cmd.ExecuteNonQuery();


                DBConnection.con.Close();


                if (rows > 0)
                {
                    MessageBox.Show(
                        "Category deleted successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);


                    LoadCategories();

                    ClearCategoryFields();
                }
                else
                {
                    MessageBox.Show(
                        "Category was not found.",
                        "Delete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }


                MessageBox.Show(
                    "This category cannot be deleted because " +
                    "it may be connected to existing menu items.\n\n" +
                    ex.Message,
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }


                MessageBox.Show(
                    "Error deleting category.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CLEAR

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearCategoryFields();
        }


        private void ClearCategoryFields()
        {
            // Reset category ComboBox
            cmbCategory.SelectedIndex = -1;

            // Clear description
            txtDescription.Clear();

            // Remove table selection
            dataGridView1.ClearSelection();

            // Focus category
            cmbCategory.Focus();
        }



        // SEARCH

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() == "")
            {
                LoadCategories();
                return;
            }


            try
            {
                string query = @"
                    SELECT
                        CategoryID,
                        CategoryName,
                        [Description ] AS Description
                    FROM CATEGORY
                    WHERE
                        CAST(CategoryID AS VARCHAR) LIKE @Search
                        OR CategoryName LIKE @Search
                        OR [Description ] LIKE @Search
                    ORDER BY CategoryID ASC";


                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        DBConnection.con);


                da.SelectCommand.Parameters.AddWithValue(
                    "@Search",
                    "%" + txtSearch.Text.Trim() + "%");


                DataTable dt =
                    new DataTable();


                da.Fill(dt);


                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching categories.\n\n" +
                    ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        // SELECT CATEGORY FROM DATAGRIDVIEW

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }


            try
            {
                DataGridViewRow row =
                    dataGridView1.Rows[e.RowIndex];


                string categoryName =
                    row.Cells[1].Value?.ToString();


                if (!string.IsNullOrEmpty(categoryName))
                {
                    cmbCategory.SelectedItem =
                        categoryName;
                }
                else
                {
                    cmbCategory.SelectedIndex = -1;
                }


                // Description
                txtDescription.Text =
                    row.Cells[2].Value?.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error selecting category.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // DASHBOARD

        private void btndashBoard_Click(object sender, EventArgs e)
        {
            DashBoard dashboardForm = new DashBoard();
            dashboardForm.Show();
            this.Hide();
        }

        private void cmbCategoryID_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadMenuItems()
        {
            try
            {
                string query = @"
                    SELECT
                        M.ItemID,
                        M.ItemName,
                        M.CategoryID,
                        C.CategoryName,
                        M.UnitPrice,
                        M.StockQuantity
                    FROM MENUITEMS M
                    INNER JOIN CATEGORY C
                        ON M.CategoryID = C.CategoryID
                    ORDER BY M.ItemID ASC";


                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        DBConnection.con);


                DataTable dt = new DataTable();

                da.Fill(dt);


                dataGridView2.AutoGenerateColumns = true;

                dataGridView2.DataSource = null;

                dataGridView2.DataSource = dt;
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

        private void btnAddM_Click(object sender, EventArgs e)
        {
            if (txtItemName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the item name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtItemName.Focus();
                return;
            }


            // Validate Category
            if (cmbCategoryID.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbCategoryID.Focus();
                return;
            }


            // Validate Unit Price
            float unitPrice;

            if (!float.TryParse(
                txtUnitPrice.Text.Trim(),
                out unitPrice))
            {
                MessageBox.Show(
                    "Please enter a valid unit price.",
                    "Invalid Price",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUnitPrice.Focus();
                return;
            }


            // Validate Stock Quantity
            int stockQuantity;

            if (!int.TryParse(
                txtStockQuantity.Text.Trim(),
                out stockQuantity))
            {
                MessageBox.Show(
                    "Please enter a valid stock quantity.",
                    "Invalid Quantity",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtStockQuantity.Focus();
                return;
            }


            // Prevent negative values
            if (unitPrice < 0)
            {
                MessageBox.Show(
                    "Unit price cannot be negative.",
                    "Invalid Price",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            if (stockQuantity < 0)
            {
                MessageBox.Show(
                    "Stock quantity cannot be negative.",
                    "Invalid Quantity",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            int categoryID =
                Convert.ToInt32(
                    cmbCategoryID.SelectedValue);


            try
            {
                // Check duplicate Item Name
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM MENUITEMS
                    WHERE ItemName = @ItemName";


                SqlCommand checkCommand =
                    new SqlCommand(
                        checkQuery,
                        DBConnection.con);


                checkCommand.Parameters.AddWithValue(
                    "@ItemName",
                    txtItemName.Text.Trim());


                DBConnection.con.Open();


                int exists =
                    Convert.ToInt32(
                        checkCommand.ExecuteScalar());


                DBConnection.con.Close();


                if (exists > 0)
                {
                    MessageBox.Show(
                        "This menu item already exists.",
                        "Duplicate Item",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }


                // Insert Menu Item
                string query = @"
                    INSERT INTO MENUITEMS
                    (
                        ItemName,
                        CategoryID,
                        UnitPrice,
                        StockQuantity
                    )
                    VALUES
                    (
                        @ItemName,
                        @CategoryID,
                        @UnitPrice,
                        @StockQuantity
                    )";


                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con);


                cmd.Parameters.AddWithValue(
                    "@ItemName",
                    txtItemName.Text.Trim());


                cmd.Parameters.AddWithValue(
                    "@CategoryID",
                    categoryID);


                cmd.Parameters.AddWithValue(
                    "@UnitPrice",
                    unitPrice);


                cmd.Parameters.AddWithValue(
                    "@StockQuantity",
                    stockQuantity);


                DBConnection.con.Open();


                cmd.ExecuteNonQuery();


                DBConnection.con.Close();


                MessageBox.Show(
                    "Menu item added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);


                LoadMenuItems();

                ClearMenuItemFields();
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }


                MessageBox.Show(
                    "Error adding menu item.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUpdateM_Click(object sender, EventArgs e)
        {
            // Check selected row
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a menu item from the table.",
                    "Select Menu Item",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            if (dataGridView2.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show(
                    "Invalid menu item selection.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            int itemID =
                Convert.ToInt32(
                    dataGridView2.CurrentRow.Cells[0].Value);


            // Validate Item Name
            if (txtItemName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the item name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // Validate Category
            if (cmbCategoryID.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // Validate Price
            float unitPrice;

            if (!float.TryParse(
                txtUnitPrice.Text.Trim(),
                out unitPrice))
            {
                MessageBox.Show(
                    "Please enter a valid unit price.",
                    "Invalid Price",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            // Validate Stock
            int stockQuantity;

            if (!int.TryParse(
                txtStockQuantity.Text.Trim(),
                out stockQuantity))
            {
                MessageBox.Show(
                    "Please enter a valid stock quantity.",
                    "Invalid Quantity",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            if (unitPrice < 0 ||
                stockQuantity < 0)
            {
                MessageBox.Show(
                    "Price and stock quantity cannot be negative.",
                    "Invalid Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            int categoryID =
                Convert.ToInt32(
                    cmbCategoryID.SelectedValue);


            try
            {
                string query = @"
                    UPDATE MENUITEMS
                    SET
                        ItemName = @ItemName,
                        CategoryID = @CategoryID,
                        UnitPrice = @UnitPrice,
                        StockQuantity = @StockQuantity
                    WHERE ItemID = @ItemID";


                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con);


                cmd.Parameters.AddWithValue(
                    "@ItemName",
                    txtItemName.Text.Trim());


                cmd.Parameters.AddWithValue(
                    "@CategoryID",
                    categoryID);


                cmd.Parameters.AddWithValue(
                    "@UnitPrice",
                    unitPrice);


                cmd.Parameters.AddWithValue(
                    "@StockQuantity",
                    stockQuantity);


                cmd.Parameters.AddWithValue(
                    "@ItemID",
                    itemID);


                DBConnection.con.Open();


                int rows =
                    cmd.ExecuteNonQuery();


                DBConnection.con.Close();


                if (rows > 0)
                {
                    MessageBox.Show(
                        "Menu item updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);


                    LoadMenuItems();

                    ClearMenuItemFields();
                }
                else
                {
                    MessageBox.Show(
                        "Menu item was not found.",
                        "Update",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }


                MessageBox.Show(
                    "Error updating menu item.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDeleteM_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a menu item from the table.",
                    "Select Menu Item",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            int itemID =
                Convert.ToInt32(
                    dataGridView2.CurrentRow.Cells[0].Value);


            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to delete this menu item?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);


            if (result != DialogResult.Yes)
            {
                return;
            }


            try
            {
                string query = @"
                    DELETE FROM MENUITEMS
                    WHERE ItemID = @ItemID";


                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        DBConnection.con);


                cmd.Parameters.AddWithValue(
                    "@ItemID",
                    itemID);


                DBConnection.con.Open();


                int rows =
                    cmd.ExecuteNonQuery();


                DBConnection.con.Close();


                if (rows > 0)
                {
                    MessageBox.Show(
                        "Menu item deleted successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);


                    LoadMenuItems();

                    ClearMenuItemFields();
                }
                else
                {
                    MessageBox.Show(
                        "Menu item was not found.",
                        "Delete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }


                MessageBox.Show(
                    "Error deleting menu item.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClearM_Click(object sender, EventArgs e)
        {
            ClearMenuItemFields();
        }
        private void ClearMenuItemFields()
        {
            txtItemName.Clear();

            cmbCategoryID.SelectedIndex = -1;

            txtUnitPrice.Clear();

            txtStockQuantity.Clear();

            dataGridView2.ClearSelection();

            txtItemName.Focus();
        }

        private void btnSearchM_Click(object sender, EventArgs e)
        {
            if (txtSearchItem.Text.Trim() == "")
            {
                LoadMenuItems();
                return;
            }


            try
            {
                string query = @"
                    SELECT
                        M.ItemID,
                        M.ItemName,
                        M.CategoryID,
                        C.CategoryName,
                        M.UnitPrice,
                        M.StockQuantity
                    FROM MENUITEMS M
                    INNER JOIN CATEGORY C
                        ON M.CategoryID = C.CategoryID
                    WHERE
                        CAST(M.ItemID AS VARCHAR) LIKE @Search
                        OR M.ItemName LIKE @Search
                        OR C.CategoryName LIKE @Search
                    ORDER BY M.ItemID ASC";


                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        DBConnection.con);


                da.SelectCommand.Parameters.AddWithValue(
                    "@Search",
                    "%" +
                    txtSearchItem.Text.Trim() +
                    "%");


                DataTable dt =
                    new DataTable();


                da.Fill(dt);


                dataGridView2.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching menu items.\n\n" +
                    ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0)
            {
                return;
            }


            try
            {
                DataGridViewRow row =
                    dataGridView2.Rows[e.RowIndex];


                // Item Name
                txtItemName.Text =
                    row.Cells[1].Value?.ToString();


                // CategoryID
                if (row.Cells[2].Value != null)
                {
                    cmbCategoryID.SelectedValue =
                        Convert.ToInt32(
                            row.Cells[2].Value);
                }


                // Unit Price
                txtUnitPrice.Text =
                    row.Cells[4].Value?.ToString();


                // Stock Quantity
                txtStockQuantity.Text =
                    row.Cells[5].Value?.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error selecting menu item.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadCategoryComboBox()
        {
            try
            {
                string query = @"
            SELECT CategoryID, CategoryName
            FROM CATEGORY
            ORDER BY CategoryName ASC";

                SqlDataAdapter da = new SqlDataAdapter(
                    query,
                    DBConnection.con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmbCategoryID.DataSource = null;

                cmbCategoryID.DisplayMember = "CategoryName";
                cmbCategoryID.ValueMember = "CategoryID";

                cmbCategoryID.DataSource = dt;

                cmbCategoryID.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading categories.\n\n" + ex.Message);
            }
        }
    }

}