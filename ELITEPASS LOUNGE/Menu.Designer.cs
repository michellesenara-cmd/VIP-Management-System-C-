namespace ELITEPASS_LOUNGE
{
    partial class Menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabCategories = new System.Windows.Forms.TabPage();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabMenuItems = new System.Windows.Forms.TabPage();
            this.txtSearchItem = new System.Windows.Forms.TextBox();
            this.cmbCategoryID = new System.Windows.Forms.ComboBox();
            this.txtStockQuantity = new System.Windows.Forms.TextBox();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.btnSearchM = new System.Windows.Forms.Button();
            this.btnClearM = new System.Windows.Forms.Button();
            this.btnDeleteM = new System.Windows.Forms.Button();
            this.btnUpdateM = new System.Windows.Forms.Button();
            this.btnAddM = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.btndashBoard = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabMenuItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.label1.Location = new System.Drawing.Point(275, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(293, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "Menu Management ";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabCategories);
            this.tabControl1.Controls.Add(this.tabMenuItems);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(12, 54);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(910, 469);
            this.tabControl1.TabIndex = 2;
            // 
            // tabCategories
            // 
            this.tabCategories.BackColor = System.Drawing.Color.Black;
            this.tabCategories.Controls.Add(this.cmbCategory);
            this.tabCategories.Controls.Add(this.txtSearch);
            this.tabCategories.Controls.Add(this.dataGridView1);
            this.tabCategories.Controls.Add(this.btnSearch);
            this.tabCategories.Controls.Add(this.btnClear);
            this.tabCategories.Controls.Add(this.btnDelete);
            this.tabCategories.Controls.Add(this.btnUpdate);
            this.tabCategories.Controls.Add(this.btnAdd);
            this.tabCategories.Controls.Add(this.txtDescription);
            this.tabCategories.Controls.Add(this.label4);
            this.tabCategories.Controls.Add(this.label3);
            this.tabCategories.Location = new System.Drawing.Point(4, 34);
            this.tabCategories.Name = "tabCategories";
            this.tabCategories.Padding = new System.Windows.Forms.Padding(3);
            this.tabCategories.Size = new System.Drawing.Size(902, 431);
            this.tabCategories.TabIndex = 0;
            this.tabCategories.Text = "Categories ";
            this.tabCategories.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // cmbCategory
            // 
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(205, 30);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(252, 33);
            this.cmbCategory.TabIndex = 13;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(163, 244);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(233, 30);
            this.txtSearch.TabIndex = 12;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(75, 300);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(760, 128);
            this.dataGridView1.TabIndex = 11;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Tan;
            this.btnSearch.Location = new System.Drawing.Point(27, 244);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(97, 33);
            this.btnSearch.TabIndex = 10;
            this.btnSearch.Text = "Search ";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Tan;
            this.btnClear.Location = new System.Drawing.Point(421, 171);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(97, 33);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Tan;
            this.btnDelete.Location = new System.Drawing.Point(296, 171);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(97, 33);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Tan;
            this.btnUpdate.Location = new System.Drawing.Point(163, 171);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(97, 33);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Tan;
            this.btnAdd.Location = new System.Drawing.Point(27, 171);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(97, 33);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(205, 87);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(482, 51);
            this.txtDescription.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(22, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(154, 25);
            this.label4.TabIndex = 2;
            this.label4.Text = "Category Name ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(22, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Description ";
            // 
            // tabMenuItems
            // 
            this.tabMenuItems.BackColor = System.Drawing.Color.Black;
            this.tabMenuItems.Controls.Add(this.txtSearchItem);
            this.tabMenuItems.Controls.Add(this.cmbCategoryID);
            this.tabMenuItems.Controls.Add(this.txtStockQuantity);
            this.tabMenuItems.Controls.Add(this.txtUnitPrice);
            this.tabMenuItems.Controls.Add(this.txtItemName);
            this.tabMenuItems.Controls.Add(this.btnSearchM);
            this.tabMenuItems.Controls.Add(this.btnClearM);
            this.tabMenuItems.Controls.Add(this.btnDeleteM);
            this.tabMenuItems.Controls.Add(this.btnUpdateM);
            this.tabMenuItems.Controls.Add(this.btnAddM);
            this.tabMenuItems.Controls.Add(this.label8);
            this.tabMenuItems.Controls.Add(this.label7);
            this.tabMenuItems.Controls.Add(this.label6);
            this.tabMenuItems.Controls.Add(this.label5);
            this.tabMenuItems.Controls.Add(this.dataGridView2);
            this.tabMenuItems.Location = new System.Drawing.Point(4, 34);
            this.tabMenuItems.Name = "tabMenuItems";
            this.tabMenuItems.Padding = new System.Windows.Forms.Padding(3);
            this.tabMenuItems.Size = new System.Drawing.Size(902, 431);
            this.tabMenuItems.TabIndex = 1;
            this.tabMenuItems.Text = "Menu Items ";
            this.tabMenuItems.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // txtSearchItem
            // 
            this.txtSearchItem.Location = new System.Drawing.Point(144, 261);
            this.txtSearchItem.Name = "txtSearchItem";
            this.txtSearchItem.Size = new System.Drawing.Size(241, 30);
            this.txtSearchItem.TabIndex = 14;
            // 
            // cmbCategoryID
            // 
            this.cmbCategoryID.FormattingEnabled = true;
            this.cmbCategoryID.Location = new System.Drawing.Point(564, 38);
            this.cmbCategoryID.Name = "cmbCategoryID";
            this.cmbCategoryID.Size = new System.Drawing.Size(228, 33);
            this.cmbCategoryID.TabIndex = 13;
            this.cmbCategoryID.SelectedIndexChanged += new System.EventHandler(this.cmbCategoryID_SelectedIndexChanged);
            // 
            // txtStockQuantity
            // 
            this.txtStockQuantity.Location = new System.Drawing.Point(494, 108);
            this.txtStockQuantity.Name = "txtStockQuantity";
            this.txtStockQuantity.Size = new System.Drawing.Size(100, 30);
            this.txtStockQuantity.TabIndex = 12;
            // 
            // txtUnitPrice
            // 
            this.txtUnitPrice.Location = new System.Drawing.Point(143, 106);
            this.txtUnitPrice.Name = "txtUnitPrice";
            this.txtUnitPrice.Size = new System.Drawing.Size(140, 30);
            this.txtUnitPrice.TabIndex = 11;
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(144, 39);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(241, 30);
            this.txtItemName.TabIndex = 10;
            // 
            // btnSearchM
            // 
            this.btnSearchM.BackColor = System.Drawing.Color.Tan;
            this.btnSearchM.Location = new System.Drawing.Point(32, 258);
            this.btnSearchM.Name = "btnSearchM";
            this.btnSearchM.Size = new System.Drawing.Size(85, 37);
            this.btnSearchM.TabIndex = 9;
            this.btnSearchM.Text = "Search ";
            this.btnSearchM.UseVisualStyleBackColor = false;
            this.btnSearchM.Click += new System.EventHandler(this.btnSearchM_Click);
            // 
            // btnClearM
            // 
            this.btnClearM.BackColor = System.Drawing.Color.Tan;
            this.btnClearM.Location = new System.Drawing.Point(477, 185);
            this.btnClearM.Name = "btnClearM";
            this.btnClearM.Size = new System.Drawing.Size(85, 37);
            this.btnClearM.TabIndex = 8;
            this.btnClearM.Text = "Clear";
            this.btnClearM.UseVisualStyleBackColor = false;
            this.btnClearM.Click += new System.EventHandler(this.btnClearM_Click);
            // 
            // btnDeleteM
            // 
            this.btnDeleteM.BackColor = System.Drawing.Color.Tan;
            this.btnDeleteM.Location = new System.Drawing.Point(329, 185);
            this.btnDeleteM.Name = "btnDeleteM";
            this.btnDeleteM.Size = new System.Drawing.Size(85, 37);
            this.btnDeleteM.TabIndex = 7;
            this.btnDeleteM.Text = "Delete";
            this.btnDeleteM.UseVisualStyleBackColor = false;
            this.btnDeleteM.Click += new System.EventHandler(this.btnDeleteM_Click);
            // 
            // btnUpdateM
            // 
            this.btnUpdateM.BackColor = System.Drawing.Color.Tan;
            this.btnUpdateM.Location = new System.Drawing.Point(175, 185);
            this.btnUpdateM.Name = "btnUpdateM";
            this.btnUpdateM.Size = new System.Drawing.Size(85, 37);
            this.btnUpdateM.TabIndex = 6;
            this.btnUpdateM.Text = "Update";
            this.btnUpdateM.UseVisualStyleBackColor = false;
            this.btnUpdateM.Click += new System.EventHandler(this.btnUpdateM_Click);
            // 
            // btnAddM
            // 
            this.btnAddM.BackColor = System.Drawing.Color.Tan;
            this.btnAddM.Location = new System.Drawing.Point(32, 185);
            this.btnAddM.Name = "btnAddM";
            this.btnAddM.Size = new System.Drawing.Size(85, 37);
            this.btnAddM.TabIndex = 5;
            this.btnAddM.Text = "Add";
            this.btnAddM.UseVisualStyleBackColor = false;
            this.btnAddM.Click += new System.EventHandler(this.btnAddM_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Location = new System.Drawing.Point(324, 109);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(145, 25);
            this.label8.TabIndex = 4;
            this.label8.Text = "Stock Quantity ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(27, 111);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 25);
            this.label7.TabIndex = 3;
            this.label7.Text = "Unit Price ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(411, 42);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 25);
            this.label6.TabIndex = 2;
            this.label6.Text = "Category ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(27, 39);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(111, 25);
            this.label5.TabIndex = 1;
            this.label5.Text = "Item Name ";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(6, 323);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(893, 152);
            this.dataGridView2.TabIndex = 0;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // btndashBoard
            // 
            this.btndashBoard.BackColor = System.Drawing.Color.Tan;
            this.btndashBoard.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndashBoard.Location = new System.Drawing.Point(712, 12);
            this.btndashBoard.Name = "btndashBoard";
            this.btndashBoard.Size = new System.Drawing.Size(196, 37);
            this.btndashBoard.TabIndex = 9;
            this.btndashBoard.Text = "DashBoard";
            this.btndashBoard.UseVisualStyleBackColor = false;
            this.btndashBoard.Click += new System.EventHandler(this.btndashBoard_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImage = global::ELITEPASS_LOUNGE.Properties.Resources._1;
            this.ClientSize = new System.Drawing.Size(920, 524);
            this.Controls.Add(this.btndashBoard);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label1);
            this.Name = "Menu";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Menu_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabCategories.ResumeLayout(false);
            this.tabCategories.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabMenuItems.ResumeLayout(false);
            this.tabMenuItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabCategories;
        private System.Windows.Forms.TabPage tabMenuItems;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button btnSearchM;
        private System.Windows.Forms.Button btnClearM;
        private System.Windows.Forms.Button btnDeleteM;
        private System.Windows.Forms.Button btnUpdateM;
        private System.Windows.Forms.Button btnAddM;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtStockQuantity;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.TextBox txtSearchItem;
        private System.Windows.Forms.ComboBox cmbCategoryID;
        private System.Windows.Forms.Button btndashBoard;
        private System.Windows.Forms.ComboBox cmbCategory;
    }
}