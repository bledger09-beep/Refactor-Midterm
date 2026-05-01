using System;
using System.Windows.Forms;

namespace ATM
{
    public partial class MainForm : Form
    {
        private readonly Customer currentCustomer;
        private readonly SQLHelper databaseHelper;
        private readonly BankingService bankingService;

        private CheckingAccount checkingAccount;
        private SavingsAccount savingsAccount;

        private const decimal TransactionAmount = 100m;

        public MainForm(Customer customer, SQLHelper databaseHelper)
        {
            InitializeComponent();

            currentCustomer = customer;
            this.databaseHelper = databaseHelper;
            bankingService = new BankingService();

            LoadAccounts();
        }

        private void LoadAccounts()
        {
            try
            {
                (checkingAccount, savingsAccount) =
                    databaseHelper.GetAccounts(currentCustomer.CustomerNumber);

                UpdateAccountBalanceLabels();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading accounts: " + ex.Message);
            }
        }

        private void UpdateAccountBalanceLabels()
        {
            lblChecking.Text = "Checking: " + checkingAccount.Balance.ToString("C");
            lblSavings.Text = "Savings: " + savingsAccount.Balance.ToString("C");
        }

        private void btnDepositChecking_Click(object sender, EventArgs e)
        {
            ProcessTransaction(() => bankingService.Deposit(checkingAccount, TransactionAmount));
        }

        private void btnWithdrawChecking_Click(object sender, EventArgs e)
        {
            ProcessTransaction(() => bankingService.Withdraw(checkingAccount, TransactionAmount));
        }

        private void btnDepositToSavings_Click(object sender, EventArgs e)
        {
            ProcessTransaction(() => bankingService.Deposit(savingsAccount, TransactionAmount));
        }

        private void btnWithdrawSavings_Click(object sender, EventArgs e)
        {
            ProcessTransaction(() => bankingService.Withdraw(savingsAccount, TransactionAmount));
        }

        private void btnTransferToSavings_Click(object sender, EventArgs e)
        {
            ProcessTransaction(() => bankingService.Transfer(checkingAccount, savingsAccount, TransactionAmount));
        }

        private void btnTransferToChecking_Click(object sender, EventArgs e)
        {
            ProcessTransaction(() => bankingService.Transfer(savingsAccount, checkingAccount, TransactionAmount));
        }

        private void ProcessTransaction(Action transaction)
        {
            try
            {
                transaction();
                UpdateAccountBalanceLabels();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Transaction error: " + ex.Message);
            }
        }
    }
}