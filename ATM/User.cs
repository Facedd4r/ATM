using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    sealed class User
    {
        private Account currentAccount;
        private CurrentAccount currentAccountObj;
        private CreditAccount creditAccountObj;
        private DebitAccount debitAccountObj;

        public User()
        {
            currentAccountObj = new CurrentAccount();
            creditAccountObj = new CreditAccount();
            debitAccountObj = new DebitAccount();
            currentAccount = currentAccountObj; // счет по умолчанию
        }

        public void MakeDeposit(Account currentAccount, decimal value)
        {
            if (currentAccount == null)
            {
                Console.WriteLine("Счет не выбран");
                return;
            }
            // Проверка для автоматического пополнения дебетового счета
            if (value > 1000000)
            {
                debitAccountObj.MakeDeposit(2000);
                Console.WriteLine("Автоматически пополнен дебетовый счет на 2000 руб.");
            }
            currentAccount.MakeDeposit(value);
        }

        public bool Withdrew(Account currentAccount, decimal value)
        {
            if (currentAccount == null)
            {
                Console.WriteLine("Счет не выбран");
                return false;
            }
            if (currentAccount.Withdrew(value))
                return true;
            return false;
            
        }

        
        public Account ChooseAccount(string accountType)
        {
            
            if (accountType == "1")
            {
                currentAccount = currentAccountObj;
                Console.WriteLine("Выбран текущий счет");
            }
            else if (accountType == "2")
            {
                currentAccount = creditAccountObj;
                Console.WriteLine("Выбран кредитный счет");

            }
            else if (accountType == "3")
            {
                if (creditAccountObj.GetBalance() < -20000)
                {
                    Console.WriteLine("Работа с дебетовым счетом запрещена, так как кредитный счет имеет баланс менее -20 000 руб.");
                    currentAccount = null;
                }
                else
                {
                    currentAccount = debitAccountObj;
                    Console.WriteLine("Выбран дебетовый счет");
                }
            }
            else
            {
                Console.WriteLine("Неверный тип счета");
                currentAccount = null;
            }
            return currentAccount;
        }
        public void ShowAccountsInfo()
        {
            Console.WriteLine("\nИнформация о счетах:");
            Console.WriteLine($"Текущий счет: {currentAccountObj.GetBalance()} руб.");
            Console.WriteLine($"Кредитный счет: {creditAccountObj.GetBalance()} руб.");
            Console.WriteLine($"Дебетовый счет: {debitAccountObj.GetBalance()} руб.");
            Console.WriteLine($"Общий баланс: {Account.GetTotalBalance()} руб.");
            Console.WriteLine($"Текущий выбранный счет: {currentAccount?.GetType()?.Name}");
        }
        public bool Transfer(string fromAccountType, string toAccountType, decimal value)
        {
            Account fromAccount = GetAccountByType(fromAccountType);
            Account toAccount = GetAccountByType(toAccountType);

            if (fromAccount == null || toAccount == null)
            {
                Console.WriteLine("Ошибка выбора счетов");
                return false;
            }

            // Проверка запрета на работу с дебетовым счетом
            if ((fromAccount is DebitAccount || toAccount is DebitAccount) &&
                creditAccountObj.GetBalance() < -20000)
            {
                Console.WriteLine("Операция с дебетовым счетом запрещена, так как кредитный счет имеет баланс менее -20 000 руб.");
                return false;
            }

            // Пытаемся снять деньги с исходного счета
            if (fromAccount.Withdrew(value))
            {
                // Если снятие успешно, пополняем целевой счет
                toAccount.MakeDeposit(value);

                // Проверка для автоматического пополнения дебетового счета
                if (value > 1000000)
                {
                    debitAccountObj.MakeDeposit(2000);
                    Console.WriteLine("Автоматически пополнен дебетовый счет на 2000 руб.");
                }

                return true;
            }
            else
            {
                Console.WriteLine("Недостаточно средств или превышен лимит для перевода");
                return false;
            }
        }
        private Account GetAccountByType(string accountType)
        {
            switch (accountType)
            {
                case "1": return currentAccountObj;
                case "2": return creditAccountObj;
                case "3": return debitAccountObj;
                default: return null;
            }
        }
    }
}
