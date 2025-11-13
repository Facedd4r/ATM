namespace ATM
{
    class Program
    {
        static void Main(string[] args)
        {
            User user = new User();
            
            decimal value;
            while (true)
            {
                Console.WriteLine("Выберете тип счета");
                Console.WriteLine("1 - Текущий счет");
                Console.WriteLine("2 - Кредитный счет");
                Console.WriteLine("3 - Дебетовый счет");
                string accountType = Console.ReadLine();
                //user.ChooseAccount(accountType);
                Console.WriteLine("1 - Пополнить счет");
                Console.WriteLine("2 - Снять деньги со счета");
                Console.WriteLine("3 - Показать информацию о счетах");
                Console.WriteLine("4 - Перевод между счетами");
                string result = Console.ReadLine();
                if (result == "1")
                {
                    Console.WriteLine("Введите сумму пополнения");
                    value = Convert.ToDecimal(Console.ReadLine());
                    user.MakeDeposit(user.ChooseAccount(accountType),value);
                    //Console.WriteLine("Успешно");
                }
                else if (result == "2")
                {
                    Console.WriteLine("Введите сумму снятия");
                    value = Convert.ToDecimal(Console.ReadLine());
                    if (user.Withdrew(user.ChooseAccount(accountType), value))
                    {
                        Console.WriteLine("Успешно");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка");
                    }
                }
                else if (result == "3")
                {
                    user.ShowAccountsInfo();
                }
                else if (result == "4")
                {
                    Console.WriteLine("Выберите счет-отправитель:");
                    Console.WriteLine("1 - Текущий счет");
                    Console.WriteLine("2 - Кредитный счет");
                    Console.WriteLine("3 - Дебетовый счет");
                    string fromAccountType = Console.ReadLine();

                    Console.WriteLine("Выберите счет-получатель:");
                    Console.WriteLine("1 - Текущий счет");
                    Console.WriteLine("2 - Кредитный счет");
                    Console.WriteLine("3 - Дебетовый счет");
                    string toAccountType = Console.ReadLine();

                    Console.WriteLine("Введите сумму перевода");
                    value = Convert.ToDecimal(Console.ReadLine());

                    if (user.Transfer(fromAccountType, toAccountType, value))
                    {
                        Console.WriteLine("Перевод выполнен успешно");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка перевода");
                    }
                }
                else
                {
                    Console.WriteLine("Выбрано неверное действие, попробуйте снова");
                    continue;
                }
            }

        }
    }
}
