#nullable disable 
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ProjectOFBank
{
    public class BankManager : IBankService
    {
        private List<User> AllUsers;
        private const string UserDataFile = "users.json";
        private Random random = new Random();

        public BankManager()
        {
            AllUsers = LoadUsers();

            if (!File.Exists(UserDataFile) && AllUsers.Count == 1 && AllUsers[0].Username == "admin")
            {
                SaveUsers();
            }
        }

        private string GenerateCardNumber()
        {
            string number = "";
            for (int i = 0; i < 16; i++)
            {
                number += random.Next(0, 10);
            }
            return number;
        }

        private string GeneratePinCode()
        {
            return random.Next(1000, 10000).ToString();
        }

        public void SaveUsers()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(AllUsers, options);
                File.WriteAllText(UserDataFile, jsonString);
                Console.WriteLine("Data saved successfully (JSON).");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}");
            }
        }

        private List<User> LoadUsers()
        {
            if (!File.Exists(UserDataFile))
            {
                var admin = new Admin("admin", "admin123", "9999000011112222", "1234", 0.0m);
                admin.Transactions.Add(new Transaction { Amount = 0.0m, Date = DateTime.Now, Type = TransactionType.Register, NewBalance = 0.0m });
                return new List<User> { admin };
            }

            try
            {
                string jsonString = File.ReadAllText(UserDataFile);
                var loadedUsers = JsonSerializer.Deserialize<List<User>>(jsonString);

                List<User> finalUsers = new List<User>();
                foreach (var u in loadedUsers)
                {
                    if (u.Role == "Admin")
                    {
                        // ახლა Admin-ის კონსტრუქტორსაც გადაეცემა ბალანსი
                        var admin = new Admin(u.Username, u.Password, u.CardNumber, u.PinCode, u.Balance);
                        admin.Transactions = u.Transactions;
                        finalUsers.Add(admin);
                    }
                    else
                    {
                        // Client-საც გადაეცემა ბალანსი
                        var client = new Client(u.Username, u.Password, u.CardNumber, u.PinCode, u.Balance);
                        client.Transactions = u.Transactions;
                        finalUsers.Add(client);
                    }
                }

                return finalUsers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data. Creating new default admin. Details: {ex.Message}");
                var admin = new Admin("admin", "admin123", "9999000011112222", "1234", 0.0m);
                admin.Transactions.Add(new Transaction { Amount = 0.0m, Date = DateTime.Now, Type = TransactionType.Register, NewBalance = 0.0m });
                return new List<User> { admin };
            }
        }

        public User Login(string cardNumber, string pin)
        {
            User user = AllUsers.FirstOrDefault(u => u.CardNumber == cardNumber && u.PinCode == pin);

            if (user != null)
            {
                Console.WriteLine("Login successful.");
            }
            else
            {
                Console.WriteLine("Invalid Card Number or PIN.");
            }
            return user;
        }

        public (bool Success, string Card, string Pin) Register(string uname, string pass)
        {
            string newCard = GenerateCardNumber();
            string newPin = GeneratePinCode();

            if (AllUsers.Any(u => u.CardNumber == newCard))
            {
                Console.WriteLine("Card conflict detected. Retrying registration.");
                return (false, null, null);
            }

            var newUser = new Client(uname, pass, newCard, newPin, 0.0m);
            newUser.Transactions.Add(new Transaction { Amount = 0.0m, Date = DateTime.Now, Type = TransactionType.Register, NewBalance = 0.0m });
            AllUsers.Add(newUser);
            SaveUsers();
            Console.WriteLine($"User {uname} registered successfully!");
            return (true, newCard, newPin);
        }

        public void PerformDeposit(User user, decimal amount)
        {
            user.Deposit(amount);
            SaveUsers();
        }

        public void PerformWithdraw(User user, decimal amount)
        {
            user.Withdraw(amount);
            SaveUsers();
        }

        public void HandleAdminLoan(Admin adminUser, string clientCardNumber, decimal amount)
        {
            User userFound = AllUsers.FirstOrDefault(u => u.CardNumber == clientCardNumber && u.Role == "Client");

            if (userFound is Client clientToApprove)
            {
                adminUser.ApproveLoan(clientToApprove, amount);
                SaveUsers();
            }
            else
            {
                Console.WriteLine("Client card not found or user is not a Client.");
            }
        }

        public List<Transaction> GetTransactionHistory(User user)
        {
            return user.Transactions;
        }
    }
}