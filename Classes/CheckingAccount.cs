namespace ATM
{
    //CheckingAccount inherits from Account
    public class CheckingAccount : Account
    {
        public CheckingAccount() : base()
        {
        }

        public CheckingAccount(int accountId, decimal balance)
            : base(accountId, balance)
        {
        }

        //polymorphism: CheckingAccount has its own version of withdraw.
        public override bool Withdraw(decimal amount)
        {
            return base.Withdraw(amount);
        }
    }
}
