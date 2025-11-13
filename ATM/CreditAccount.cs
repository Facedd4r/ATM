using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    sealed class CreditAccount : Account
    {
        private decimal creditbill;
        public override void MakeDeposit(decimal value)
        {
            base.MakeDeposit(value);
            creditbill += value;
        }


        public override bool Withdrew(decimal value)
        {
            base.Withdrew(value);
            if (value > 30000)
            {
                Console.WriteLine("Превышен лимит снятия за операцию: 30 000 руб.");
                return false;
            }
            creditbill -= value;
            return true;
        }

        public override decimal GetBalance()
        {
            return creditbill;
        }
    }
}
