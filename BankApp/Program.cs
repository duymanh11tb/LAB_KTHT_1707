using BankApp;
using BankApp.Services;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

using var bus = new KafkaEventBus("localhost:9092");
var accountService = new AccountService(bus);
var analyticsService = new AnalyticsService(bus);

Thread.Sleep(1000);

accountService.CreateAccount("1", "Đoàn Duy Mạnh");
accountService.Deposit("1", 500000);
accountService.Withdraw("1", 200000);
accountService.CreateAccount("2", "John");
accountService.Deposit("2", 1000000);
accountService.Withdraw("2", 300000);

Thread.Sleep(2000);
