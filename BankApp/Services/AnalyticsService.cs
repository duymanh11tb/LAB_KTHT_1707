using BankApp.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankApp.Services
{
    public class AnalyticsService
    {
        private double _totalDeposited = 0;
        private double _totalWithdrawn = 0;
        public AnalyticsService(KafkaEventBus bus)
        {
            bus.Subscribe<MoneyDepositedEvent>(handleDeposit);
            bus.Subscribe<MoneyWithDrawnEvent>(handleWithdraw);
        }
        private void handleDeposit(MoneyDepositedEvent e)
        {
            _totalDeposited += e.Amount;
            Console.WriteLine($"{DateTime.Now}[Analytics Service]" + $"Total Deposited: {_totalDeposited}");

        }
        private void handleWithdraw(MoneyWithDrawnEvent e)
        {
            _totalWithdrawn += e.Amount;
            Console.WriteLine($"{DateTime.Now}[Analytics Service]" + $"Total Withdrawn: {_totalWithdrawn}");
        }
    }
    
}
