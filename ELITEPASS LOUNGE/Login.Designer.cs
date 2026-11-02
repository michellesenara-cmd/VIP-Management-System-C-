namespace ELITEPASS_LOUNGE
{
    partial class Login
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
            this.PassWord = new System.Windows.Forms.Label();
            this.LabelError = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.LReg = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtPassWord = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.label1.Location = new System.Drawing.Point(311, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(486, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "LOGIN TO ELITEPASS LOUNGE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(49, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "User Name ";
            // 
            // PassWord
            // 
            this.PassWord.AutoSize = true;
            this.PassWord.BackColor = System.Drawing.Color.Transparent;
            this.PassWord.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PassWord.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.PassWord.Location = new System.Drawing.Point(54, 92);
            this.PassWord.Name = "PassWord";
            this.PassWord.Size = new System.Drawing.Size(146, 29);
            this.PassWord.TabIndex = 2;
            this.PassWord.Text = "Pass Word ";
            // 
            // LabelError
            // 
            this.LabelError.AutoSize = true;
            this.LabelError.BackColor = System.Drawing.Color.Transparent;
            this.LabelError.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelError.ForeColor = System.Drawing.Color.Red;
            this.LabelError.Location = new System.Drawing.Point(110, 151);
            this.LabelError.Name = "LabelError";
            this.LabelError.Size = new System.Drawing.Size(337, 18);
            this.LabelError.TabIndex = 3;
            this.LabelError.Text = "User Name or Pass Word cannot be empty.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(312, 448);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(367, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "If you don\'t have an account. Please ";
            // 
            // LReg
            // 
            this.LReg.AutoSize = true;
            this.LReg.BackColor = System.Drawing.Color.Transparent;
            this.LReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LReg.ForeColor = System.Drawing.SystemColors.Highlight;
            this.LReg.Location = new System.Drawing.Point(698, 448);
            this.LReg.Name = "LReg";
            this.LReg.Size = new System.Drawing.Size(88, 25);
            this.LReg.TabIndex = 5;
            this.LReg.Text = "Register ";
            this.LReg.Click += new System.EventHandler(this.LReg_Click);
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(288, 34);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(253, 22);
            this.txtUserName.TabIndex = 6;
            // 
            // txtPassWord
            // 
            this.txtPassWord.Location = new System.Drawing.Point(288, 99);
            this.txtPassWord.Name = "txtPassWord";
            this.txtPassWord.Size = new System.Drawing.Size(253, 22);
            this.txtPassWord.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(190, 208);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(182, 65);
            this.button1.TabIndex = 8;
            this.button1.Text = "Login ";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.txtUserName);
            this.panel1.Controls.Add(this.txtPassWord);
            this.panel1.Controls.Add(this.PassWord);
            this.panel1.Controls.Add(this.LabelError);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(232, 121);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(616, 298);
            this.panel1.TabIndex = 9;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ELITEPASS_LOUNGE.Properties.Resources._1;
            this.ClientSize = new System.Drawing.Size(989, 559);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.LReg);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Name = "Login";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Login_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label PassWord;
        private System.Windows.Forms.Label LabelError;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label LReg;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtPassWord;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel1;
    }
}