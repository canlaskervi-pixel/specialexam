using static System.Net.Mime.MediaTypeNames;

namespace inters
{
    public partial class frmNowRegister : Form
    {
        public frmNowRegister()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {

            string username = txtuser.Text.Trim();
            string password = txtpassword.Text.Trim();
            // Check if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return; // Stop the login process
            }
            // Create database connection object
            DBConnect db = new DBConnect();
            try
            {
                db.Open(); // Open database connection
                           // SQL query to count matching username and password
                string query = "SELECT COUNT(*) FROM users WHERE username = @username AND password = @password";
                // Create MySQL command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                new MySql.Data.MySqlClient.MySqlCommand(query,
                db.Connection);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                // Execute query and get result (number of matched records)
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); // Release command resources
                               // If exactly 1 record found, login successful
                if (count == 1)
                {
                    MessageBox.Show("Login Successful!");
                    // Open Dashboard form
                    frmdashboard dashboard = new frmdashboard();
                    dashboard.Show();
                    // Hide current Login form
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtuser_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void chkcheck_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShow.Checked)
            {
                txtpassword.PasswordChar = '\0';
            }
            else
            {
                txtpassword.PasswordChar = '•';

            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
            if (chkShow.Checked)
            {
                txtpassword.PasswordChar = '\0';
            }
            else
            {
                txtpassword.PasswordChar = '•';

            }

        }
    }


}

