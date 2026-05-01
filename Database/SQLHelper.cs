using System;
using Microsoft.Data.SqlClient;

namespace ATM
{
    public class SQLHelper
    {
        private readonly string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bledg\source\repos\ATM\ATMDatabase.mdf;Integrated Security=True";

        public SQLHelper()
        {
        }

        public Customer Login(string customerNumber, string pin)
        {
            try
            {
                using SqlConnection sqlConnection = new SqlConnection(connectionString);

                sqlConnection.Open();

                string query = "SELECT CustomerNumber, Pin FROM Customers WHERE CustomerNumber = @CustomerNumber AND Pin = @Pin";

                using SqlCommand command = new SqlCommand(query, sqlConnection);
                command.Parameters.AddWithValue("@CustomerNumber", customerNumber);
                command.Parameters.AddWithValue("@Pin", pin);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new Customer(
                        reader["CustomerNumber"].ToString(),
                        reader["Pin"].ToString()
                    );
                }

                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Database login error: " + ex.Message);
            }
        }

        public (CheckingAccount checkingAccount, SavingsAccount savingsAccount) GetAccounts(string customerNumber)
        {
            try
            {
                //these starting balances are temporary until your database account table is connected
                CheckingAccount checkingAccount = new CheckingAccount(1, 500m);
                SavingsAccount savingsAccount = new SavingsAccount(2, 1000m);

                return (checkingAccount, savingsAccount);
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading accounts: " + ex.Message);
            }
        }
    }
}