#nullable disable 
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectOFBank
{
    class Program
    {
        static IBankService manager = new BankManager();
        static User currentUser = null;

        static void Main(string[] args)
        {
            bool isRunning = true;
            while (isRunning)
            {
                if (currentUser == null)
                {
                    ShowLoginMenu();
                }
                else
                {
                    ShowUserMenu();
                }

                if (!isRunning) break;
                Console.WriteLine("\n----------------------------------------");
            }
            Console.WriteLine("Application finished.");
        }

        static void ShowLoginMenu()
        {
            Console.WriteLine("\n*** ATM - Card Login ***");
            Console.WriteLine("1. Insert Card (Login)");
            Console.WriteLine("2. Get New Card (Register)");
            Console.WriteLine("3. Exit");
            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Login();
                    break;
                case "2":
                    Register();
                    break;
                case "3":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
        }

        static void ShowUserMenu()
        {
            if (currentUser == null) return;

            Console.WriteLine($"\n*** Welcome, {currentUser.Username} - Card: {currentUser.CardNumber.MaskCardNumber()} ***");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. View Transaction History");

            if (currentUser.Role == "Admin")
            {
                Console.WriteLine("5. Approve Loan (Admin)");
            }

            Console.WriteLine("6. Logout (Eject Card)");
            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    currentUser.CheckBalance();
                    break;
                case "2":
                    DepositOperation();
                    break;
                case "3":
                    WithdrawOperation();
                    break;
                case "4":
                    ViewTransactionHistory();
                    break;
                case "5":
                    if (currentUser.Role == "Admin") AdminLoanSetup();
                    break;
                case "6":
                    currentUser = null;
                    break;
                default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
        }

        static void Login()
        {
            Console.Write("Enter Card Number (e.g., 9999000011112222): ");
            string cardNumber = Console.ReadLine();
            Console.Write("Enter PIN (e.g., 1234): ");
            string pin = Console.ReadLine();

            if (cardNumber != null && pin != null)
            {
                currentUser = manager.Login(cardNumber, pin);
            }
        }

        static void Register()
        {
            Console.Write("Enter desired Username: ");
            string uname = Console.ReadLine();
            Console.Write("Enter desired Password: ");
            string pass = Console.ReadLine();

            if (uname != null && pass != null)
            {
                var result = manager.Register(uname, pass);
                if (result.Success)
                {
                    Console.WriteLine($"\n*** Your new card is ready! ***");
                    Console.WriteLine($"Card Number: {result.Card}");
                    Console.WriteLine($"PIN Code: {result.Pin}");
                    Console.WriteLine("Please remember these details for login.");
                }
            }
        }

        static void ViewTransactionHistory()
        {
            Console.WriteLine("\n--- Transaction History ---");
            var history = manager.GetTransactionHistory(currentUser);

            if (history != null && history.Count > 0)
            {
                foreach (var t in history.OrderByDescending(t => t.Date).Take(10))
                {
                    Console.WriteLine(t.ToString());
                }
            }
            else
            {
                Console.WriteLine("No transactions found.");
            }
        }

        static void DepositOperation()
        {
            Console.Write("Amount to deposit: ");
            try
            {
                if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
                {
                    manager.PerformDeposit(currentUser, amount);
                }
                else
                {
                    throw new ArgumentException("Deposit amount must be a positive number.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Deposit Failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        static void WithdrawOperation()
        {
            Console.Write("Amount to withdraw: ");
            try
            {
                if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    manager.PerformWithdraw(currentUser, amount);
                }
                else
                {
                    throw new ArgumentException("Withdrawal amount must be a number.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Withdrawal Failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        static void AdminLoanSetup()
        {
            if (currentUser is Admin adminUser)
            {
                Console.Write("Enter Client CARD NUMBER for loan approval: ");
                string clientCardNumber = Console.ReadLine();
                Console.Write("Loan amount to approve: ");

                if (clientCardNumber != null && decimal.TryParse(Console.ReadLine(), out decimal loanAmount) && loanAmount > 0)
                {
                    manager.HandleAdminLoan(adminUser, clientCardNumber, loanAmount);
                }
                else
                {
                    Console.WriteLine("Valid input is required.");
                }
            }
        }
    }
}