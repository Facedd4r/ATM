using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    class Account
    {
        protected static decimal balance;
        
        public virtual void MakeDeposit(decimal value)
        {
            balance += value;
        }

        public virtual bool Withdrew(decimal value)
        {
            if (value > 30000)
            {
                return false;
            }
            balance -= value;
            return true;
        }

        public static decimal GetTotalBalance()
        {
            return balance;
        }
        public virtual decimal GetBalance()
        {
            return balance;
        }

    }
}
