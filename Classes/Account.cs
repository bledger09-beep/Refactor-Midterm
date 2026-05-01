using System;

namespace ATM
{
    //abstract base class for all accounts
    public abstract class Account
    {
        public int AccountId { get; set; }
        public decimal Balance { get; private set; }

        protected Account()
        {
            AccountId = 0;
            Balance = 0m;
        }

        protected Account(int accountId, decimal balance)
        {
            AccountId = accountId;
            Balance = balance;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than zero.");
            }

            Balance += amount;
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be greater than zero.");
            }

            if (amount > Balance)
            {
                return false;
            }

            Balance -= amount;
            return true;
        }

        public void TransferTo(Account destinationAccount, decimal amount)
        {
            if (destinationAccount == null)
            {
                throw new ArgumentNullException(nameof(destinationAccount));
            }

            if (!Withdraw(amount))
            {
                throw new InvalidOperationException("Insufficient funds for transfer.");
            }

            destinationAccount.Deposit(amount);
        }
    }
}