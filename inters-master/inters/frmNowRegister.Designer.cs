namespace inters
{
    partial class frmNowRegister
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNowRegister));
            txtuser = new TextBox();
            txtpassword = new TextBox();
            btnlogin = new Button();
            chkShow = new CheckBox();
            SuspendLayout();
            // 
            // txtuser
            // 
            txtuser.Location = new Point(155, 201);
            txtuser.Name = "txtuser";
            txtuser.PlaceholderText = "Username:";
            txtuser.Size = new Size(444, 23);
            txtuser.TabIndex = 0;
            txtuser.TextChanged += txtuser_TextChanged;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(155, 249);
            txtpassword.Name = "txtpassword";
            txtpassword.PasswordChar = '•';
            txtpassword.PlaceholderText = "Password:";
            txtpassword.Size = new Size(444, 23);
            txtpassword.TabIndex = 1;
            txtpassword.TextChanged += txtpassword_TextChanged;
            // 
            // btnlogin
            // 
            btnlogin.Location = new Point(155, 293);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(210, 66);
            btnlogin.TabIndex = 2;
            btnlogin.Text = "LOG IN";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click;
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.Location = new Point(446, 318);
            chkShow.Name = "chkShow";
            chkShow.Size = new Size(108, 19);
            chkShow.TabIndex = 3;
            chkShow.Text = "Show Password";
            chkShow.UseVisualStyleBackColor = true;
            chkShow.CheckedChanged += chkcheck_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(chkShow);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(txtuser);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtuser;
        private TextBox txtpassword;
        private Button btnlogin;
        private CheckBox chkShow;
    }
}
