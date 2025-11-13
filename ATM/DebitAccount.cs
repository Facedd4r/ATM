using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    sealed class DebitAccount : Account
    {
        private decimal debitbill;
        public override void MakeDeposit(decimal value)
        {
            base.MakeDeposit(value);   
            debitbill += value;
        }
        
        public override bool Withdrew(decimal value)
        {
            base.Withdrew(value);
            if (value > 30000)
            {
                Console.WriteLine("Превышен лимит снятия за операцию: 30 000 руб.");
                return false;
            }
            debitbill -= value;
            return true;
        }
        public override decimal GetBalance()
        {
            return debitbill;
        }
    }
}
