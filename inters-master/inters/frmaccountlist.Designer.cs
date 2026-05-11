namespace inters
{
    partial class frmaccountlist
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmaccountlist));
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvAccountList = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtAge = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvAccountList).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 52);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(288, 23);
            txtSearch.TabIndex = 1;
            txtSearch.Text = "txtSearch";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(324, 52);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvAccountList
            // 
            dgvAccountList.AllowUserToAddRows = false;
            dgvAccountList.AllowUserToDeleteRows = false;
            dgvAccountList.AllowUserToResizeColumns = false;
            dgvAccountList.AllowUserToResizeRows = false;
            dgvAccountList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAccountList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvAccountList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAccountList.Location = new Point(12, 81);
            dgvAccountList.Name = "dgvAccountList";
            dgvAccountList.Size = new Size(407, 246);
            dgvAccountList.TabIndex = 3;
            dgvAccountList.CellClick += dgvAccountList_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 192, 0);
            btnAdd.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(440, 296);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(142, 31);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Blue;
            btnEdit.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(605, 261);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(131, 29);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "EDIT";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(605, 296);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(131, 31);
            btnDelete.TabIndex = 6;
            btnDelete.Tag = "";
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(440, 81);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(170, 23);
            txtFirstName.TabIndex = 7;
            txtFirstName.Text = "txtFirstName";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(440, 120);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(170, 23);
            txtLastName.TabIndex = 8;
            txtLastName.Text = "txtLastname";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(440, 162);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(170, 23);
            txtAge.TabIndex = 9;
            txtAge.Text = "txtAge";
            // 
            // frmaccountlist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(765, 354);
            Controls.Add(txtAge);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvAccountList);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Name = "frmaccountlist";
            Text = "frmaccountlist";
            Load += frmaccountlist_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAccountList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvAccountList;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtAge;
    }
}