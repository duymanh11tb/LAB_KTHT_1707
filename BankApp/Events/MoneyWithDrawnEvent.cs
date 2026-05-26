using System;
using System.Collections.Generic;
using System.Text;

namespace BankApp.Events
{
    public record MoneyWithDrawnEvent(string AccountId, double Amount) : IEvent
    {
    }
}
