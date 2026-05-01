using System;
using System.Windows.Forms;

namespace ATM
{
    public partial class LoginForm : Form
    {
        private readonly SQLHelper databaseHelper;

        public LoginForm()
        {
            InitializeComponent();
            databaseHelper = new SQLHelper();
            txtPin.PasswordChar = '*';
        }

        private void txtPin_TextChanged(object sender, EventArgs e)
        {
            txtPin.PasswordChar = '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string customerNumber = txtCustomerNumber.Text.Trim();
            string pin = txtPin.Text.Trim();

            if (!IsValidLoginInput(customerNumber, pin))
            {
                return;
            }

            try
            {
                Customer customer = databaseHelper.Login(customerNumber, pin);

                if (customer != null)
                {
                    MainForm mainForm = new MainForm(customer, databaseHelper);
                    mainForm.Show();
                    Hide();
                }
                else
                {
                    MessageBox.Show("Invalid customer number or PIN.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }

        private bool IsValidLoginInput(string customerNumber, string pin)
        {
            if (string.IsNullOrWhiteSpace(customerNumber))
            {
                MessageBox.Show("Please enter a customer number.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(pin))
            {
                MessageBox.Show("Please enter a PIN.");
                return false;
            }

            return true;
        }
    }
}