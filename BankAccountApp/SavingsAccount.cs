using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountApp
{
    public class SavingsAccount :BankAccount 
    {
        public decimal InterrestRate { get; set; }
        public SavingsAccount(string owner , decimal interrestRate) : base(owner + $"( {interrestRate}% )")
        {
            InterrestRate = interrestRate;

        }

    }
}
