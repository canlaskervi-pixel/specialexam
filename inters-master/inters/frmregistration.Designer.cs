namespace inters
{
    partial class frmregistration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmregistration));
            m = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtUser = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            txtCellphone = new TextBox();
            button1 = new Button();
            textBox1 = new TextBox();
            txtAge = new Label();
            SuspendLayout();
            // 
            // m
            // 
            m.AutoSize = true;
            m.BackColor = Color.IndianRed;
            m.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            m.Location = new Point(256, 34);
            m.Name = "m";
            m.Size = new Size(261, 30);
            m.TabIndex = 0;
            m.Text = "Register Account System ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(241, 149);
            label2.Name = "label2";
            label2.Size = new Size(91, 21);
            label2.TabIndex = 1;
            label2.Text = "Username:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaption;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(243, 180);
            label3.Name = "label3";
            label3.Size = new Size(86, 21);
            label3.TabIndex = 2;
            label3.Text = "Password:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ActiveCaption;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(208, 211);
            label4.Name = "label4";
            label4.Size = new Size(121, 21);
            label4.TabIndex = 3;
            label4.Text = "Email Address:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ActiveCaption;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(165, 240);
            label5.Name = "label5";
            label5.Size = new Size(164, 21);
            label5.TabIndex = 4;
            label5.Text = "Cell Phone Number:";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(338, 149);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(309, 23);
            txtUser.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(338, 180);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(309, 23);
            txtPassword.TabIndex = 6;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(338, 209);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(309, 23);
            txtEmail.TabIndex = 7;
            // 
            // txtCellphone
            // 
            txtCellphone.Location = new Point(338, 238);
            txtCellphone.Name = "txtCellphone";
            txtCellphone.Size = new Size(309, 23);
            txtCellphone.TabIndex = 8;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 192, 0);
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(482, 342);
            button1.Name = "button1";
            button1.Size = new Size(110, 34);
            button1.TabIndex = 9;
            button1.Text = "Register Now";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(338, 267);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(309, 23);
            textBox1.TabIndex = 10;
            // 
            // txtAge
            // 
            txtAge.AutoSize = true;
            txtAge.BackColor = SystemColors.ActiveCaption;
            txtAge.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(238, 265);
            txtAge.Name = "txtAge";
            txtAge.RightToLeft = RightToLeft.No;
            txtAge.Size = new Size(44, 21);
            txtAge.TabIndex = 11;
            txtAge.Text = "Age:";
            // 
            // frmregistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(900, 395);
            Controls.Add(txtAge);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(txtCellphone);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(txtUser);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(m);
            Name = "frmregistration";
            Text = "frmregistration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label m;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtUser;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private TextBox txtCellphone;
        private Button button1;
        private TextBox textBox1;
        private Label txtAge;
    }
}