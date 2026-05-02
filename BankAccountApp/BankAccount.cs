using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountApp
{
    public class BankAccount
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }
        public decimal Balance { get; private set; }
        public BankAccount(string owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;
        }

        public string Deposit(decimal amount)
        {
            if (amount <= 0)
                return $"you can not deposit  {amount} $ ";
            if (amount >= 20000)
                return "You have reached the  limit";
            Balance += amount;
            return "The deposit has been successfully made";

        }

        public string Withdraw(decimal amount)
        {
            if (amount <= 0)
                return $"you can not withdraw {amount} $ ";
            if (amount > Balance)
                return " Sorry You Dont have enough money $$ pooor ";
            Balance -= amount;
            return "The deposit has been successfully made";
        }
    }
}
