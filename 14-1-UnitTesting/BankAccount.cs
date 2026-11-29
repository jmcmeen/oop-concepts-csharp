namespace _14_1_UnitTesting
{
    /// <summary>
    /// Models a simple BankAccount. This is the code under test: the project
    /// 14-1-UnitTesting.Tests checks that it does what it should.
    /// </summary>
    public class BankAccount
    {
        //public auto-implemented properties
        public string Owner { get; }
        public decimal Balance { get; private set; }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="owner">The account owner's name</param>
        /// <param name="openingBalance">The starting balance, 0 if not given</param>
        public BankAccount(string owner, decimal openingBalance = 0)
        {
            if (string.IsNullOrWhiteSpace(owner))
            {
                throw new ArgumentException("An account needs an owner.", nameof(owner));
            }

            if (openingBalance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(openingBalance), "The opening balance can't be negative.");
            }

            Owner = owner;
            Balance = openingBalance;
        }

        /// <summary>
        /// Adds money to the account
        /// </summary>
        /// <param name="amount">How much to deposit; must be more than 0</param>
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "A deposit must be more than 0.");
            }

            Balance += amount;
        }

        /// <summary>
        /// Takes money out of the account
        /// </summary>
        /// <param name="amount">How much to withdraw; must be more than 0 and no more than the balance</param>
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "A withdrawal must be more than 0.");
            }

            if (amount > Balance)
            {
                throw new InvalidOperationException("Not enough money in the account.");
            }

            Balance -= amount;
        }

        /// <summary>
        /// Moves money from this account to another one
        /// </summary>
        /// <param name="other">The account to move the money to</param>
        /// <param name="amount">How much to move</param>
        public void TransferTo(BankAccount other, decimal amount)
        {
            //check the other account first, so a bad transfer never takes money out
            ArgumentNullException.ThrowIfNull(other);

            //Withdraw first: if it throws, the other account is never changed
            Withdraw(amount);
            other.Deposit(amount);
        }
    }
}
