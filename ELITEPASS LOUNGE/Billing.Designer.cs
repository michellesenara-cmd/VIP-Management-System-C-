namespace ELITEPASS_LOUNGE
{
    partial class Billing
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblSubTotal = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.cmbVIPMember = new System.Windows.Forms.ComboBox();
            this.cmbMenuItem = new System.Windows.Forms.ComboBox();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.btnAddToOrder = new System.Windows.Forms.Button();
            this.btnRemoveSelectedItems = new System.Windows.Forms.Button();
            this.btnCompleteSale = new System.Windows.Forms.Button();
            this.btnCancelNewOrder = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btndashBoard = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.label1.Location = new System.Drawing.Point(312, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Billing Screen ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(17, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "VIP Member ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(17, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Menu Item";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(412, 89);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Qty";
            // 
            // lblSubTotal
            // 
            this.lblSubTotal.AutoSize = true;
            this.lblSubTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTotal.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblSubTotal.Location = new System.Drawing.Point(639, 327);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Size = new System.Drawing.Size(98, 25);
            this.lblSubTotal.TabIndex = 4;
            this.lblSubTotal.Text = "SubTotal:";
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscount.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblDiscount.Location = new System.Drawing.Point(639, 352);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(94, 25);
            this.lblDiscount.TabIndex = 5;
            this.lblDiscount.Text = "Discount:";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblTotal.Location = new System.Drawing.Point(671, 377);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(62, 25);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "Total:";
            // 
            // cmbVIPMember
            // 
            this.cmbVIPMember.FormattingEnabled = true;
            this.cmbVIPMember.Location = new System.Drawing.Point(163, 37);
            this.cmbVIPMember.Name = "cmbVIPMember";
            this.cmbVIPMember.Size = new System.Drawing.Size(202, 24);
            this.cmbVIPMember.TabIndex = 7;
            // 
            // cmbMenuItem
            // 
            this.cmbMenuItem.FormattingEnabled = true;
            this.cmbMenuItem.Location = new System.Drawing.Point(163, 90);
            this.cmbMenuItem.Name = "cmbMenuItem";
            this.cmbMenuItem.Size = new System.Drawing.Size(202, 24);
            this.cmbMenuItem.TabIndex = 8;
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(473, 92);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(100, 22);
            this.txtQty.TabIndex = 9;
            // 
            // btnAddToOrder
            // 
            this.btnAddToOrder.BackColor = System.Drawing.Color.Tan;
            this.btnAddToOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToOrder.Location = new System.Drawing.Point(618, 81);
            this.btnAddToOrder.Name = "btnAddToOrder";
            this.btnAddToOrder.Size = new System.Drawing.Size(129, 36);
            this.btnAddToOrder.TabIndex = 10;
            this.btnAddToOrder.Text = "Add to Order";
            this.btnAddToOrder.UseVisualStyleBackColor = false;
            this.btnAddToOrder.Click += new System.EventHandler(this.btnAddToOrder_Click);
            // 
            // btnRemoveSelectedItems
            // 
            this.btnRemoveSelectedItems.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnRemoveSelectedItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveSelectedItems.Location = new System.Drawing.Point(22, 327);
            this.btnRemoveSelectedItems.Name = "btnRemoveSelectedItems";
            this.btnRemoveSelectedItems.Size = new System.Drawing.Size(238, 35);
            this.btnRemoveSelectedItems.TabIndex = 12;
            this.btnRemoveSelectedItems.Text = "Remove Selected Items ";
            this.btnRemoveSelectedItems.UseVisualStyleBackColor = false;
            this.btnRemoveSelectedItems.Click += new System.EventHandler(this.btnRemoveSelectedItems_Click);
            // 
            // btnCompleteSale
            // 
            this.btnCompleteSale.BackColor = System.Drawing.Color.Green;
            this.btnCompleteSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompleteSale.Location = new System.Drawing.Point(22, 389);
            this.btnCompleteSale.Name = "btnCompleteSale";
            this.btnCompleteSale.Size = new System.Drawing.Size(238, 35);
            this.btnCompleteSale.TabIndex = 13;
            this.btnCompleteSale.Text = "Complete Sale";
            this.btnCompleteSale.UseVisualStyleBackColor = false;
            this.btnCompleteSale.Click += new System.EventHandler(this.btnCompleteSale_Click);
            // 
            // btnCancelNewOrder
            // 
            this.btnCancelNewOrder.BackColor = System.Drawing.Color.IndianRed;
            this.btnCancelNewOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelNewOrder.Location = new System.Drawing.Point(275, 389);
            this.btnCancelNewOrder.Name = "btnCancelNewOrder";
            this.btnCancelNewOrder.Size = new System.Drawing.Size(238, 35);
            this.btnCancelNewOrder.TabIndex = 14;
            this.btnCancelNewOrder.Text = "Cancel/ New Order ";
            this.btnCancelNewOrder.UseVisualStyleBackColor = false;
            this.btnCancelNewOrder.Click += new System.EventHandler(this.btnCancelNewOrder_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(22, 145);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(848, 166);
            this.dataGridView1.TabIndex = 15;
            // 
            // btndashBoard
            // 
            this.btndashBoard.BackColor = System.Drawing.Color.Tan;
            this.btndashBoard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndashBoard.Location = new System.Drawing.Point(742, 21);
            this.btndashBoard.Name = "btndashBoard";
            this.btndashBoard.Size = new System.Drawing.Size(196, 37);
            this.btndashBoard.TabIndex = 16;
            this.btndashBoard.Text = "DashBoard";
            this.btndashBoard.UseVisualStyleBackColor = false;
            this.btndashBoard.Click += new System.EventHandler(this.btndashBoard_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cmbVIPMember);
            this.panel1.Controls.Add(this.btnCancelNewOrder);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.btnCompleteSale);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.btnRemoveSelectedItems);
            this.panel1.Controls.Add(this.cmbMenuItem);
            this.panel1.Controls.Add(this.lblTotal);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblDiscount);
            this.panel1.Controls.Add(this.txtQty);
            this.panel1.Controls.Add(this.lblSubTotal);
            this.panel1.Controls.Add(this.btnAddToOrder);
            this.panel1.Location = new System.Drawing.Point(43, 85);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(895, 445);
            this.panel1.TabIndex = 17;
            // 
            // Billing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ELITEPASS_LOUNGE.Properties.Resources._1;
            this.ClientSize = new System.Drawing.Size(950, 542);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btndashBoard);
            this.Controls.Add(this.label1);
            this.Name = "Billing";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Billing_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblSubTotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.ComboBox cmbVIPMember;
        private System.Windows.Forms.ComboBox cmbMenuItem;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Button btnAddToOrder;
        private System.Windows.Forms.Button btnRemoveSelectedItems;
        private System.Windows.Forms.Button btnCompleteSale;
        private System.Windows.Forms.Button btnCancelNewOrder;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btndashBoard;
        private System.Windows.Forms.Panel panel1;
    }
}