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

            //Assert: the expected value goes first, then the actual one. If the test fails,
            //xUnit's message labels them "Expected" and "Actual" in that order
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
        /// The boundary: taking out exactly the balance is allowed and leaves 0.
        /// (If Withdraw refused any amount equal to the balance by mistake, this test would catch it)
        /// </summary>
        [Fact]
        public void Withdraw_EntireBalance_LeavesZero()
        {
            BankAccount account = new BankAccount("Ada", 100);

            account.Withdraw(100);

            Assert.Equal(0, account.Balance);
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
        //(the amounts are ints because attributes can't hold decimal values; C# converts
        //them to decimal when they're passed to Deposit)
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
        /// Withdrawing nothing or a negative amount is refused too. Without this check,
        /// Withdraw(-50) would quietly add 50 to the balance
        /// </summary>
        /// <param name="amount">An amount that should be refused</param>
        [Theory]
        [InlineData(0)]
        [InlineData(-50)]
        public void Withdraw_ZeroOrNegative_Throws(int amount)
        {
            BankAccount account = new BankAccount("Ada", 100);

            Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(amount));
            Assert.Equal(100, account.Balance);
        }

        /// <summary>
        /// An account can't open with a negative balance
        /// </summary>
        [Fact]
        public void NewAccount_NegativeOpeningBalance_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BankAccount("Ada", -1));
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
        /// Transferring to no account at all is refused, and the money stays put
        /// </summary>
        [Fact]
        public void TransferTo_NullAccount_ThrowsAndKeepsTheMoney()
        {
            BankAccount from = new BankAccount("Ada", 100);

            Assert.Throws<ArgumentNullException>(() => from.TransferTo(null!, 40));
            Assert.Equal(100, from.Balance);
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
