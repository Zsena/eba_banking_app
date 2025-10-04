using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace EBA.Models
{
    public class Account
    {
        public decimal Balance { get; private set; }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Az összegnek pozitívnak kell lennie.");
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Az összegnek pozitívnak kell lennie.");
            if (amount > Balance) throw new InvalidOperationException("Nincs elég fedezet.");
            Balance -= amount;
        }
    }
}
