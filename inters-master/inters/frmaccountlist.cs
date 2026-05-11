using Microsoft.VisualBasic.Devices;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace inters
{
    public partial class frmaccountlist : Form
    {
        private int selectedId = -1;
        public frmaccountlist()
        {
            InitializeComponent();


        }

        private void AccountLoad()
        {
            string search = txtSearch.Text.Trim();


            DBConnect db = new DBConnect();
            try
            {

                db.Open();

                string query = @"SELECT id, firstname, lastname, age
                FROM accounts
                WHERE firstname LIKE @search
                OR lastname LIKE @search
                OR age LIKE @search";

                MySql.Data.MySqlClient.MySqlCommand cmd = new
                MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                MySql.Data.MySqlClient.MySqlDataAdapter adapter =
                new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);

                System.Data.DataTable table = new System.Data.DataTable();

                adapter.Fill(table);

                dgvAccountList.DataSource = table;

                dgvAccountList.Columns["id"].HeaderText = "Student ID";
                dgvAccountList.Columns["firstname"].HeaderText = "First Name";
                dgvAccountList.Columns["lastname"].HeaderText = "Last Name";
                dgvAccountList.Columns["age"].HeaderText = "Age";

                // Dispose command and adapter to free resources
                adapter.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                // Show error message if something goes wrong
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Always close the database connection
                db.Close();

            }
        }
        private void frmaccountlist_Load(object sender, EventArgs e)
        {
            AccountLoad();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            AccountLoad();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Please select an account first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this account?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                DBConnect db = new DBConnect();

                try
                {
                    db.Open();

                    string query = "DELETE FROM accounts WHERE id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, db.Connection);

                    cmd.Parameters.AddWithValue("@id", selectedId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Account deleted successfully.");

                    AccountLoad();

                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtAge.Clear();

                    selectedId = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    db.Close();
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            int age;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }
            if (int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age");
            }
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "INSERT INTO accounts (firstname,lastname,age)VALUES(@firstname,@lastname,@age)";
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@firstname", firstName);
                cmd.Parameters.AddWithValue("@lastname", lastName);
                cmd.Parameters.AddWithValue("@age", age);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Account added successfully");
                AccountLoad();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { db.Close(); }
        }

        private void dgvAccountList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAccountList.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["id"].Value);

                txtFirstName.Text = row.Cells["firstname"].Value.ToString();
                txtLastName.Text = row.Cells["lastname"].Value.ToString();
                txtAge.Text = row.Cells["age"].Value.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Please select an account first.");
                return;
            }

            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            int age;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = @"UPDATE accounts 
                         SET firstname = @firstname,
                             lastname = @lastname,
                             age = @age
                         WHERE id = @id";

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@firstname", firstName);
                cmd.Parameters.AddWithValue("@lastname", lastName);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@id", selectedId);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Account updated successfully.");

                AccountLoad();

                txtFirstName.Clear();
                txtLastName.Clear();
                txtAge.Clear();

                selectedId = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
