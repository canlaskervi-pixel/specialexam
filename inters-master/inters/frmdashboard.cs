using System;
using System.Windows.Forms;

namespace inters
{
    public partial class frmdashboard : Form
    {
        public frmdashboard()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            frmaccountlist accountList = new frmaccountlist();
            accountList.Show();
            this.Hide();
        }
    }
}