// User.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectOFBank
{
    public enum TransactionType { Deposit, Withdraw, Loan, Register }

    public class Transaction
    {
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        public decimal NewBalance { get; set; }

        public override string ToString()
        {
            return $"[{Date:yyyy-MM-dd HH:mm}] {Type}: {Amount:C}. New Balance: {NewBalance:C}";
        }
    }

    public class User
    {
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string CardNumber { get; private set; }
        public string PinCode { get; private set; }
        public decimal Balance { get; protected set; }
        public string Role { get; protected set; }

        public List<Transaction> Transactions { get; set; }

        public User(string username, string password, string cardNumber, string pinCode, decimal initialBalance = 0.0m)
        {
            Username = username;
            Password = password;
            CardNumber = cardNumber;
            PinCode = pinCode;
            Balance = initialBalance;
            Role = "Client";
            Transactions = new List<Transaction>();
        }

        public virtual bool Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Transactions.Add(new Transaction { Amount = amount, Date = DateTime.Now, Type = TransactionType.Deposit, NewBalance = Balance });
                Console.WriteLine($"Deposited {amount:C}. New Balance: {Balance:C}");
                return true;
            }
            Console.WriteLine("Deposit amount must be positive.");
            return false;
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (amount > 0 && Balance >= amount)
            {
                Balance -= amount;
                Transactions.Add(new Transaction { Amount = amount, Date = DateTime.Now, Type = TransactionType.Withdraw, NewBalance = Balance });
                Console.WriteLine($"Withdrew {amount:C}. New Balance: {Balance:C}");
                return true;
            }
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
            }
            else
            {
                Console.WriteLine("Insufficient Balance.");
            }
            return false;
        }

        public void CheckBalance()
        {
            Console.WriteLine($"Current Balance: {Balance:C}");
        }
    }

    public class Client : User
    {
        public Client(string username, string password, string cardNumber, string pinCode, decimal initialBalance = 0.0m)
            : base(username, password, cardNumber, pinCode, initialBalance)
        {
        }
    }

    public class Admin : User
    {
        // Admin კონსტრუქტორიც იღებს ბალანსს, რათა LoadUsers-მა სწორად ჩატვირთოს მონაცემები
        public Admin(string username, string password, string cardNumber, string pinCode, decimal initialBalance = 0.0m)
        : base(username, password, cardNumber, pinCode, initialBalance)
        {
            Role = "Admin";
        }

        public bool ApproveLoan(Client client, decimal amount)
        {
            Console.WriteLine($"Admin {Username} approves a loan of {amount:C} for {client.Username}.");
            client.Deposit(amount);
            client.Transactions.Last().Type = TransactionType.Loan;
            return true;
        }
    }
}