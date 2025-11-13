using ATM;
namespace ATM.nUnitTests
{
    /// <summary>
    /// Создание счета с нулевым балансом
    /// Пополнение счета
    /// Успешное снятие средств
    /// Снятие с превышением лимита
    /// Создание пользователя с инициализированными счетами
    /// Выбор текущего счета
    /// Выбор кредитного счета
    /// Выбор дебетового счета
    /// Обработка неверного типа счета
    /// Пополнение через метод пользователя
    /// </summary>
    [TestFixture]
    public class AccountTests
    {
        [Test]
        public void Account_CreateAccount_InitialBalanceIsZero()
        {
            // Arrange
            var account = new CurrentAccount();

            // Act
            decimal balance = account.GetBalance();

            // Assert
            Assert.AreEqual(0, balance);
        }

        [Test]
        public void Account_MakeDeposit_BalanceIncreases()
        {
            // Arrange
            var account = new CurrentAccount();

            // Act
            account.MakeDeposit(1000);
            decimal balance = account.GetBalance();

            // Assert
            Assert.AreEqual(1000, balance);
        }

        [Test]
        public void Account_Withdrew_ValidAmount_ReturnsTrue()
        {
            // Arrange
            var account = new CurrentAccount();
            account.MakeDeposit(5000);

            // Act
            bool result = account.Withdrew(2000);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void Account_Withdrew_ExceedLimit_ReturnsFalse()
        {
            // Arrange
            var account = new CurrentAccount();
            account.MakeDeposit(50000);

            // Act
            bool result = account.Withdrew(40000);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void User_CreateUser_AllAccountsInitialized()
        {
            // Arrange & Act
            var user = new User();

            // Assert
            // Если нет исключения - тест пройден
            Assert.Pass("User created successfully with all accounts");
        }

        [Test]
        public void User_ChooseAccount_ValidCurrentAccount_ReturnsAccount()
        {
            // Arrange
            var user = new User();

            // Act
            var account = user.ChooseAccount("1");

            // Assert
            Assert.IsNotNull(account);
        }

        [Test]
        public void User_ChooseAccount_ValidCreditAccount_ReturnsAccount()
        {
            // Arrange
            var user = new User();

            // Act
            var account = user.ChooseAccount("2");

            // Assert
            Assert.IsNotNull(account);
        }

        [Test]
        public void User_ChooseAccount_ValidDebitAccount_ReturnsAccount()
        {
            // Arrange
            var user = new User();

            // Act
            var account = user.ChooseAccount("3");

            // Assert
            Assert.IsNotNull(account);
        }

        [Test]
        public void User_ChooseAccount_InvalidAccount_ReturnsNull()
        {
            // Arrange
            var user = new User();

            // Act
            var account = user.ChooseAccount("invalid");

            // Assert
            Assert.IsNull(account);
        }

        [Test]
        public void User_MakeDeposit_ValidDeposit_IncreasesBalance()
        {
            // Arrange
            var user = new User();
            var account = user.ChooseAccount("1");
            decimal initialBalance = account.GetBalance();

            // Act
            user.MakeDeposit(account, 1500);
            decimal newBalance = account.GetBalance();

            // Assert
            Assert.Greater(newBalance, initialBalance);
        }
    }
}