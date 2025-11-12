namespace WinFormsApp3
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
            btnlogin = new Button();
            txtuser = new TextBox();
            lbluser = new Label();
            lblpass = new Label();
            txtpass = new TextBox();
            SuspendLayout();
            // 
            // btnlogin
            // 
            btnlogin.Location = new Point(160, 199);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(85, 33);
            btnlogin.TabIndex = 0;
            btnlogin.Text = "login";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click;
            // 
            // txtuser
            // 
            txtuser.Location = new Point(146, 60);
            txtuser.Name = "txtuser";
            txtuser.Size = new Size(125, 27);
            txtuser.TabIndex = 1;
            // 
            // lbluser
            // 
            lbluser.AutoSize = true;
            lbluser.Location = new Point(49, 63);
            lbluser.Name = "lbluser";
            lbluser.Size = new Size(77, 20);
            lbluser.TabIndex = 2;
            lbluser.Text = "user name";
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Location = new Point(49, 127);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(72, 20);
            lblpass.TabIndex = 2;
            lblpass.Text = "password";
            // 
            // txtpass
            // 
            txtpass.Location = new Point(146, 127);
            txtpass.Name = "txtpass";
            txtpass.Size = new Size(125, 27);
            txtpass.TabIndex = 1;
            txtpass.UseSystemPasswordChar = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 328);
            Controls.Add(lblpass);
            Controls.Add(lbluser);
            Controls.Add(txtpass);
            Controls.Add(txtuser);
            Controls.Add(btnlogin);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnlogin;
        private TextBox txtuser;
        private Label lbluser;
        private Label lblpass;
        private TextBox txtpass;
    }
}
