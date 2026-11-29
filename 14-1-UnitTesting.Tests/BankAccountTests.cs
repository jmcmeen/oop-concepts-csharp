using _14_1_UnitTesting;

namespace _14_1_UnitTesting.Tests
{
    /// <summary>
    /// Unit tests for BankAccount. Each method marked [Fact] is one test: xUnit runs it,
    /// and it passes unless an Assert fails or an exception escapes.
    /// </summary>
    public class BankAccountTests
    {
        /// <summary>
        /// Most tests follow the same three steps, Arrange, Act, Assert:
        /// set things up, do the one thing being tested, then check the result
        /// </summary>
        [Fact]
        public void Deposit_AddsToBalance()
        {
            //Arrange
            BankAccount account = new BankAccount("Ada", 100);

            //Act
            account.Deposit(50);

            //Assert
            Assert.Equal(150, account.Balance);
        }

        /// <summary>
        /// Test names say what is being tested and what should happen, so a failing
        /// test explains itself
        /// </summary>
        [Fact]
        public void Withdraw_SubtractsFromBalance()
        {
            BankAccount account = new BankAccount("Ada", 100);

            account.Withdraw(30);

            Assert.Equal(70, account.Balance);
        }

        /// <summary>
        /// A new account with no opening balance starts at 0
        /// </summary>
        [Fact]
        public void NewAccount_StartsAtZero()
        {
            BankAccount account = new BankAccount("Grace");

            Assert.Equal(0, account.Balance);
            Assert.Equal("Grace", account.Owner);
        }

        /// <summary>
        /// Testing that bad input is refused matters as much as testing that good input
        /// works. Assert.Throws passes only if the code throws that exact exception type.
        /// </summary>
        [Fact]
        public void Withdraw_MoreThanBalance_Throws()
        {
            BankAccount account = new BankAccount("Ada", 100);

            Assert.Throws<InvalidOperationException>(() => account.Withdraw(500));

            //and the failed withdrawal didn't change the balance
            Assert.Equal(100, account.Balance);
        }

        /// <summary>
        /// A [Theory] is a test that runs once for each [InlineData] line, with those values
        /// passed in as arguments. One test method checks several cases.
        /// </summary>
        /// <param name="amount">An amount that should be refused</param>
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public void Deposit_ZeroOrNegative_Throws(int amount)
        {
            BankAccount account = new BankAccount("Ada", 100);

            Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(amount));
        }

        /// <summary>
        /// The constructor checks its arguments too
        /// </summary>
        /// <param name="owner">An owner name that should be refused</param>
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void NewAccount_WithoutOwner_Throws(string owner)
        {
            Assert.Throws<ArgumentException>(() => new BankAccount(owner));
        }

        /// <summary>
        /// A test can involve more than one object
        /// </summary>
        [Fact]
        public void TransferTo_MovesMoneyBetweenAccounts()
        {
            BankAccount from = new BankAccount("Ada", 100);
            BankAccount to = new BankAccount("Grace", 20);

            from.TransferTo(to, 40);

            Assert.Equal(60, from.Balance);
            Assert.Equal(60, to.Balance);
        }

        /// <summary>
        /// When a transfer fails, neither account should change
        /// </summary>
        [Fact]
        public void TransferTo_NotEnoughMoney_ChangesNeitherAccount()
        {
            BankAccount from = new BankAccount("Ada", 10);
            BankAccount to = new BankAccount("Grace", 20);

            Assert.Throws<InvalidOperationException>(() => from.TransferTo(to, 40));

            Assert.Equal(10, from.Balance);
            Assert.Equal(20, to.Balance);
        }
    }
}
