namespace ATM
{
    //savingsAccount inherits from Account.
    public class SavingsAccount : Account
    {
        public SavingsAccount() : base()
        {
        }

        public SavingsAccount(int accountId, decimal balance)
            : base(accountId, balance)
        {
        }

        //polymorphism: SavingsAccount has its own version of withdraw
        public override bool Withdraw(decimal amount)
        {
            return base.Withdraw(amount);
        }
    }
}