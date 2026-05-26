using System;
using System.Collections.Generic;
using System.Text;

namespace BankApp.Services
{
    public class AccountService
    {
        private readonly KafkaEventBus _bus;
        private readonly Dictionary<string, double> _accounts = new();
        public AccountService(KafkaEventBus bus)
        {
            _bus = bus;
        }
        public void CreateAccount(string accountId, string owner)
        {
            _accounts[accountId] = 0;
            Console.WriteLine($"{DateTime.Now}[AccountService]" + $"created account {accountId} for {owner}");
            _bus.Publish(new Events.AccountCreatedEvent(accountId, owner));
        } 
        public void Deposit(string accountId, double amount)
        {
            if (_accounts.ContainsKey(accountId))
            {
                _accounts[accountId] += amount;
                Console.WriteLine($"{DateTime.Now}[AccountService]" + $"deposited {amount} to account {accountId}");
                _bus.Publish(new Events.MoneyDepositedEvent(accountId, amount));
            }
        }
        public void Withdraw(string accountId, double amount)
        {
            if (_accounts[accountId] >= amount)
            {
                _accounts[accountId] -= amount;
                Console.WriteLine($"{DateTime.Now}[AccountService]" + $"withdrew {amount} from account {accountId}");
                _bus.Publish(new Events.MoneyWithDrawnEvent(accountId, amount));
            }
        }
    }
}
