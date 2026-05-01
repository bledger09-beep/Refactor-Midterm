using System;

namespace ATM
{
    //handles banking actions separately from the form
    public class BankingService
    {
        public BankingService()
        {
        }

        public void Deposit(Account account, decimal amount)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            account.Deposit(amount);
        }

        public void Withdraw(Account account, decimal amount)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            if (!account.Withdraw(amount))
            {
                throw new InvalidOperationException("Insufficient funds.");
            }
        }

        public void Transfer(Account sourceAccount, Account destinationAccount, decimal amount)
        {
            if (sourceAccount == null || destinationAccount == null)
            {
                throw new ArgumentNullException("Accounts cannot be null.");
            }

            sourceAccount.TransferTo(destinationAccount, amount);
        }
    }
}