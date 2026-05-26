using System;
using System.Collections.Generic;
using System.Text;

namespace BankApp.Events
{
    public record MoneyDepositedEvent(string AccountId, double Amount ) : IEvent
    {

    }
}
