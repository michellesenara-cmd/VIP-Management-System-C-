namespace ELITEPASS_LOUNGE
{
    partial class DashBoard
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
            this.labelAdm = new System.Windows.Forms.Label();
            this.lblTodayOrders = new System.Windows.Forms.Label();
            this.lblTodayRevenue = new System.Windows.Forms.Label();
            this.btnManageMenu = new System.Windows.Forms.Button();
            this.btnManageMembers = new System.Windows.Forms.Button();
            this.btnNewOrder = new System.Windows.Forms.Button();
            this.btnOrderHistory = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelAdm
            // 
            this.labelAdm.AutoSize = true;
            this.labelAdm.BackColor = System.Drawing.Color.Transparent;
            this.labelAdm.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAdm.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.labelAdm.Location = new System.Drawing.Point(28, 23);
            this.labelAdm.Name = "labelAdm";
            this.labelAdm.Size = new System.Drawing.Size(114, 39);
            this.labelAdm.TabIndex = 1;
            this.labelAdm.Text = "Admin";
            this.labelAdm.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblTodayOrders
            // 
            this.lblTodayOrders.AutoSize = true;
            this.lblTodayOrders.BackColor = System.Drawing.Color.Transparent;
            this.lblTodayOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTodayOrders.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTodayOrders.Location = new System.Drawing.Point(74, 88);
            this.lblTodayOrders.Name = "lblTodayOrders";
            this.lblTodayOrders.Size = new System.Drawing.Size(236, 32);
            this.lblTodayOrders.TabIndex = 2;
            this.lblTodayOrders.Text = "Today\'s Orders: 0";
            // 
            // lblTodayRevenue
            // 
            this.lblTodayRevenue.AutoSize = true;
            this.lblTodayRevenue.BackColor = System.Drawing.Color.Transparent;
            this.lblTodayRevenue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTodayRevenue.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTodayRevenue.Location = new System.Drawing.Point(411, 88);
            this.lblTodayRevenue.Name = "lblTodayRevenue";
            this.lblTodayRevenue.Size = new System.Drawing.Size(280, 32);
            this.lblTodayRevenue.TabIndex = 3;
            this.lblTodayRevenue.Text = "Today\'s Revenue: $0";
            // 
            // btnManageMenu
            // 
            this.btnManageMenu.BackColor = System.Drawing.Color.Tan;
            this.btnManageMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageMenu.Location = new System.Drawing.Point(174, 166);
            this.btnManageMenu.Name = "btnManageMenu";
            this.btnManageMenu.Size = new System.Drawing.Size(586, 38);
            this.btnManageMenu.TabIndex = 4;
            this.btnManageMenu.Text = "Manage Menu (Categories and Items)";
            this.btnManageMenu.UseVisualStyleBackColor = false;
            this.btnManageMenu.Click += new System.EventHandler(this.btnManageMenu_Click);
            // 
            // btnManageMembers
            // 
            this.btnManageMembers.BackColor = System.Drawing.Color.Tan;
            this.btnManageMembers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageMembers.Location = new System.Drawing.Point(174, 219);
            this.btnManageMembers.Name = "btnManageMembers";
            this.btnManageMembers.Size = new System.Drawing.Size(586, 38);
            this.btnManageMembers.TabIndex = 5;
            this.btnManageMembers.Text = "Manage VIP Members";
            this.btnManageMembers.UseVisualStyleBackColor = false;
            this.btnManageMembers.Click += new System.EventHandler(this.btnManageMembers_Click);
            // 
            // btnNewOrder
            // 
            this.btnNewOrder.BackColor = System.Drawing.Color.Tan;
            this.btnNewOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewOrder.Location = new System.Drawing.Point(174, 276);
            this.btnNewOrder.Name = "btnNewOrder";
            this.btnNewOrder.Size = new System.Drawing.Size(586, 38);
            this.btnNewOrder.TabIndex = 6;
            this.btnNewOrder.Text = "New Order/ Billing ";
            this.btnNewOrder.UseVisualStyleBackColor = false;
            this.btnNewOrder.Click += new System.EventHandler(this.btnNewOrder_Click);
            // 
            // btnOrderHistory
            // 
            this.btnOrderHistory.BackColor = System.Drawing.Color.Tan;
            this.btnOrderHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrderHistory.Location = new System.Drawing.Point(174, 333);
            this.btnOrderHistory.Name = "btnOrderHistory";
            this.btnOrderHistory.Size = new System.Drawing.Size(586, 38);
            this.btnOrderHistory.TabIndex = 7;
            this.btnOrderHistory.Text = "Order History ";
            this.btnOrderHistory.UseVisualStyleBackColor = false;
            this.btnOrderHistory.Click += new System.EventHandler(this.btnOrderHistory_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.IndianRed;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(174, 400);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(586, 38);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Exit ";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // DashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ELITEPASS_LOUNGE.Properties.Resources._1;
            this.ClientSize = new System.Drawing.Size(868, 546);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnOrderHistory);
            this.Controls.Add(this.btnNewOrder);
            this.Controls.Add(this.btnManageMembers);
            this.Controls.Add(this.btnManageMenu);
            this.Controls.Add(this.lblTodayRevenue);
            this.Controls.Add(this.lblTodayOrders);
            this.Controls.Add(this.labelAdm);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "DashBoard";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.DashBoard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelAdm;
        private System.Windows.Forms.Label lblTodayOrders;
        private System.Windows.Forms.Label lblTodayRevenue;
        private System.Windows.Forms.Button btnManageMenu;
        private System.Windows.Forms.Button btnManageMembers;
        private System.Windows.Forms.Button btnNewOrder;
        private System.Windows.Forms.Button btnOrderHistory;
        private System.Windows.Forms.Button btnExit;
    }
}