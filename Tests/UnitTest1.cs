using System.Security.Principal;
using ATM;
namespace Tests
{
    [TestFixture]
    public class UserTests
    {
        private User user;

        [SetUp]
        public void Setup()
        {
            user = new User();
            // Сброс статического баланса перед каждым тестом
            typeof(Account).GetField("balance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                ?.SetValue(null, 0m);
        }

        [Test]
        public void MakeDeposit_ValidAmount_ShouldIncreaseBalance()
        {
            // Arrange
            var account = user.ChooseAccount("1"); // Текущий счет
            decimal initialBalance = account.GetBalance();
            decimal depositAmount = 1000;

            // Act
            user.MakeDeposit(account, depositAmount);

            // Assert
            Assert.AreEqual(initialBalance + depositAmount, account.GetBalance());
        }

        [Test]
        public void Withdrew_AmountWithinLimit_ShouldDecreaseBalance()
        {
            // Arrange
            var account = user.ChooseAccount("1");
            user.MakeDeposit(account, 5000);
            decimal withdrawAmount = 2000;

            // Act
            bool result = user.Withdrew(account, withdrawAmount);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(3000, account.GetBalance());
        }

        [Test]
        public void Withdrew_AmountExceeds30000_ShouldReturnFalse()
        {
            // Arrange
            var account = user.ChooseAccount("1");
            user.MakeDeposit(account, 50000);
            decimal withdrawAmount = 35000;

            // Act
            bool result = user.Withdrew(account, withdrawAmount);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(50000, account.GetBalance()); // Баланс не должен измениться
        }

        [Test]
        public void Withdrew_DebitAccountWhenCreditBalanceBelowMinus20000_ShouldReturnFalse()
        {
            // Arrange
            var creditAccount = user.ChooseAccount("2");
            var debitAccount = user.ChooseAccount("3");

            // Создаем ситуацию, когда кредитный счет имеет баланс менее -20000
            user.MakeDeposit(creditAccount, 10000);
            user.Withdrew(creditAccount, 35000); // Снимаем больше чем есть

            // Act
            bool result = user.Withdrew(debitAccount, 1000);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void MakeDeposit_CurrentAccountOver1Million_ShouldAutoDeposit2000ToDebit()
        {
            // Arrange
            var currentAccount = user.ChooseAccount("1");
            var debitAccount = user.ChooseAccount("3");
            decimal initialDebitBalance = debitAccount.GetBalance();
            decimal largeDeposit = 1000001;

            // Act
            user.MakeDeposit(currentAccount, largeDeposit);

            // Assert
            Assert.AreEqual(initialDebitBalance + 2000, debitAccount.GetBalance());
        }

        [Test]
        public void Transfer_ValidAmountBetweenAccounts_ShouldSucceed()
        {
            // Arrange
            var fromAccount = user.ChooseAccount("1");
            var toAccount = user.ChooseAccount("2");
            user.MakeDeposit(fromAccount, 5000);
            decimal transferAmount = 2000;

            // Act
            bool result = user.Transfer("1", "2", transferAmount);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(3000, fromAccount.GetBalance());
            Assert.AreEqual(2000, toAccount.GetBalance());
        }

        [Test]
        public void Transfer_InsufficientFunds_ShouldReturnFalse()
        {
            // Arrange
            var fromAccount = user.ChooseAccount("1");
            var toAccount = user.ChooseAccount("2");
            user.MakeDeposit(fromAccount, 1000);
            decimal transferAmount = 2000;

            // Act
            bool result = user.Transfer("1", "2", transferAmount);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(1000, fromAccount.GetBalance()); // Баланс не должен измениться
        }

        [Test]
        public void Transfer_Exceeds30000Limit_ShouldReturnFalse()
        {
            // Arrange
            var fromAccount = user.ChooseAccount("1");
            var toAccount = user.ChooseAccount("2");
            user.MakeDeposit(fromAccount, 50000);
            decimal transferAmount = 35000;

            // Act
            bool result = user.Transfer("1", "2", transferAmount);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void ChooseAccount_InvalidType_ShouldReturnNull()
        {
            // Arrange & Act
            var result = user.ChooseAccount("5"); // Неверный тип

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public void ShowAccountsInfo_ShouldNotThrowException()
        {
            // Arrange
            user.ChooseAccount("1");
            user.MakeDeposit(user.ChooseAccount("1"), 1000);

            // Act & Assert
            Assert.DoesNotThrow(() => user.ShowAccountsInfo());
        }
    }

    [TestFixture]
    public class AccountTests
    {
        [SetUp]
        public void Setup()
        {
            // Сброс статического баланса
            typeof(Account).GetField("balance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                ?.SetValue(null, 0m);
        }

        [Test]
        public void GetTotalBalance_ShouldReturnStaticBalance()
        {
            // Arrange
            var account = new CurrentAccount();
            account.MakeDeposit(5000);

            // Act
            decimal totalBalance = Account.GetTotalBalance();

            // Assert
            Assert.AreEqual(5000, totalBalance);
        }
    }
}