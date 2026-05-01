namespace ATM
{
    public class Customer
    {
        public string CustomerNumber { get; set; }
        public string Pin { get; set; }

        public Customer()
        {
            CustomerNumber = string.Empty;
            Pin = string.Empty;
        }

        public Customer(string customerNumber, string pin)
        {
            CustomerNumber = customerNumber;
            Pin = pin;
        }
    }
}