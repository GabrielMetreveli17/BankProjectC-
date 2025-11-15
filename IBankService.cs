// IBankService.cs
using System.Collections.Generic;

namespace ProjectOFBank
{
    public interface IBankService
    {
        User Login(string cardNumber, string pin);
        (bool Success, string Card, string Pin) Register(string uname, string pass);
        void PerformDeposit(User user, decimal amount);
        void PerformWithdraw(User user, decimal amount);
        void HandleAdminLoan(Admin adminUser, string clientCardNumber, decimal amount);
        List<Transaction> GetTransactionHistory(User user);
        void SaveUsers();
    }
}