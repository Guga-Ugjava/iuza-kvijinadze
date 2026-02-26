using System.Collections.ObjectModel;
using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts;

/// <summary>
/// Represents an abstract bank account.
/// </summary>
public abstract class BankAccount
{
    private readonly string number;
    private readonly AccountOwner owner;
    private readonly string currencyCode;
    private decimal balance;
    private int bonusPoints;
    private readonly Collection<AccountCashOperation> operations;

    /// <summary>
    /// Initializes a new instance of the <see cref="BankAccount"/> class.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="uniqueNumberGenerator">The unique number generator for account numbers.</param>
    protected BankAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
        : this(owner, currencyCode, uniqueNumberGenerator, 0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BankAccount"/> class.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="numberGenerator">The function to generate account numbers.</param>
    protected BankAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
        : this(owner, currencyCode, numberGenerator, 0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BankAccount"/> class with an initial balance.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="uniqueNumberGenerator">The unique number generator for account numbers.</param>
    /// <param name="initialBalance">The initial balance for the account.</param>
    protected BankAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
    {
        ArgumentNullException.ThrowIfNull(uniqueNumberGenerator);
        this.owner = owner;
        this.currencyCode = currencyCode;
        this.number = uniqueNumberGenerator.Generate();
        this.balance = 0;
        this.bonusPoints = 0;
        this.operations = new Collection<AccountCashOperation>();
        if (initialBalance > 0)
        {
            this.Deposit(initialBalance, DateTime.Now, "Initial deposit");
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BankAccount"/> class with an initial balance.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="numberGenerator">The function to generate account numbers.</param>
    /// <param name="initialBalance">The initial balance for the account.</param>
    protected BankAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
    {
        ArgumentNullException.ThrowIfNull(numberGenerator);
        this.owner = owner;
        this.currencyCode = currencyCode;
        this.number = numberGenerator();
        this.balance = 0;
        this.bonusPoints = 0;
        this.operations = new Collection<AccountCashOperation>();
        if (initialBalance > 0)
        {
            this.Deposit(initialBalance, DateTime.Now, "Initial deposit");
        }
    }

    /// <summary>
    /// Gets the account number.
    /// </summary>
    public string Number => this.number;

    /// <summary>
    /// Gets the account balance.
    /// </summary>
    public decimal Balance => this.balance;

    /// <summary>
    /// Gets the currency code.
    /// </summary>
    public string CurrencyCode => this.currencyCode;

    /// <summary>
    /// Gets the account owner.
    /// </summary>
    public AccountOwner Owner => this.owner;

    /// <summary>
    /// Gets the account owner (alias for Owner).
    /// </summary>
    public AccountOwner AccountOwner => this.owner;

    /// <summary>
    /// Gets the bonus points.
    /// </summary>
    public int BonusPoints => this.bonusPoints;

    /// <summary>
    /// Gets the overdraft limit.
    /// </summary>
    public abstract decimal Overdraft { get; }

    /// <summary>
    /// Gets all operations for this account.
    /// </summary>
    /// <returns>A collection of all operations.</returns>
    public IReadOnlyCollection<AccountCashOperation> GetAllOperations()
    {
        return this.operations;
    }

    /// <summary>
    /// Deposits money to the account.
    /// </summary>
    /// <param name="amount">The amount to deposit.</param>
    /// <param name="dateTime">The date and time of the operation.</param>
    /// <param name="note">A note describing the operation.</param>
    public void Deposit(decimal amount, DateTime dateTime, string note)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Deposit amount must be greater than zero.", nameof(amount));
        }

        this.DepositMoneyInternal(amount);
        var rewardPoints = this.CalculateDepositRewardPoints(amount);
        this.bonusPoints += rewardPoints;

        var operation = new AccountCashOperation(amount, dateTime, note ?? "Deposit");
        this.operations.Add(operation);
    }

    /// <summary>
    /// Withdraws money from the account.
    /// </summary>
    /// <param name="amount">The amount to withdraw.</param>
    /// <param name="dateTime">The date and time of the operation.</param>
    /// <param name="note">A note describing the operation.</param>
    public void Withdraw(decimal amount, DateTime dateTime, string note)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Withdrawal amount must be greater than zero.", nameof(amount));
        }

        if (this.balance + this.Overdraft < amount)
        {
            throw new InvalidOperationException("Insufficient funds for withdrawal.");
        }

        this.WithdrawMoneyInternal(amount);
        var rewardPoints = this.CalculateWithdrawRewardPoints(amount);
        this.bonusPoints += rewardPoints;

        var operation = new AccountCashOperation(-amount, dateTime, note ?? "Withdrawal");
        this.operations.Add(operation);
    }

    /// <summary>
    /// Calculates bonus points for a deposit operation.
    /// </summary>
    /// <param name="amount">The deposit amount.</param>
    /// <returns>The number of bonus points.</returns>
    protected abstract int CalculateDepositRewardPoints(decimal amount);

    /// <summary>
    /// Calculates bonus points for a withdrawal operation.
    /// </summary>
    /// <param name="amount">The withdrawal amount.</param>
    /// <returns>The number of bonus points.</returns>
    protected abstract int CalculateWithdrawRewardPoints(decimal amount);

    /// <summary>
    /// Internal method to handle withdrawal logic.
    /// </summary>
    /// <param name="amount">The amount to withdraw.</param>
    protected void WithdrawMoneyInternal(decimal amount)
    {
        this.balance -= amount;
    }

    /// <summary>
    /// Internal method to handle deposit logic.
    /// </summary>
    /// <param name="amount">The amount to deposit.</param>
    protected void DepositMoneyInternal(decimal amount)
    {
        this.balance += amount;
    }

    public override string ToString()
    {
        return $"Account: {this.number}, Balance: {this.balance} {this.currencyCode}, BonusPoints: {this.bonusPoints}";
    }
}

