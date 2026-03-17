namespace CALOYYYY
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btblogin = new Button();
            button2 = new Button();
            lblusername = new Label();
            lblpassword = new Label();
            txtUsername = new TextBox();
            txtpassword = new TextBox();
            SuspendLayout();
            // 
            // btblogin
            // 
            btblogin.Location = new Point(293, 154);
            btblogin.Name = "btblogin";
            btblogin.Size = new Size(252, 39);
            btblogin.TabIndex = 0;
            btblogin.Text = "LOGIN";
            btblogin.UseVisualStyleBackColor = true;
            btblogin.Click += btblogin_Click;
            // 
            // button2
            // 
            button2.Location = new Point(476, 332);
            button2.Name = "button2";
            button2.Size = new Size(8, 8);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // lblusername
            // 
            lblusername.AutoSize = true;
            lblusername.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblusername.Location = new Point(196, 93);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(91, 21);
            lblusername.TabIndex = 2;
            lblusername.Text = "Username:";
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpassword.Location = new Point(196, 128);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(86, 21);
            lblpassword.TabIndex = 3;
            lblpassword.Text = "Password:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(293, 95);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(252, 23);
            txtUsername.TabIndex = 4;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(293, 125);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(252, 23);
            txtpassword.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(687, 412);
            Controls.Add(txtpassword);
            Controls.Add(txtUsername);
            Controls.Add(lblpassword);
            Controls.Add(lblusername);
            Controls.Add(button2);
            Controls.Add(btblogin);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btblogin;
        private Button button2;
        private Label lblusername;
        private Label lblpassword;
        private TextBox txtUsername;
        private TextBox txtpassword;
    }
}
