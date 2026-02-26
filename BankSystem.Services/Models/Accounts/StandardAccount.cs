using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts;

/// <summary>
/// Represents a standard bank account.
/// </summary>
public class StandardAccount : BankAccount
{
    private const decimal StandardBalanceCostPerPoint = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="StandardAccount"/> class.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="uniqueNumberGenerator">The unique number generator for account numbers.</param>
    public StandardAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
        : base(owner, currencyCode, uniqueNumberGenerator)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StandardAccount"/> class.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="numberGenerator">The function to generate account numbers.</param>
    public StandardAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
        : base(owner, currencyCode, numberGenerator)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StandardAccount"/> class with an initial balance.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="uniqueNumberGenerator">The unique number generator for account numbers.</param>
    /// <param name="initialBalance">The initial balance for the account.</param>
    public StandardAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
        : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StandardAccount"/> class with an initial balance.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="numberGenerator">The function to generate account numbers.</param>
    /// <param name="initialBalance">The initial balance for the account.</param>
    public StandardAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
        : base(owner, currencyCode, numberGenerator, initialBalance)
    {
    }

    /// <summary>
    /// Gets the overdraft limit. For standard accounts, it is always 0.
    /// </summary>
    public override decimal Overdraft => 0;

    /// <summary>
    /// Calculates bonus points for a deposit operation based on balance only.
    /// </summary>
    /// <param name="amount">The deposit amount (not used for standard account).</param>
    /// <returns>The number of bonus points.</returns>
    protected override int CalculateDepositRewardPoints(decimal amount)
    {
        return (int)Math.Max(Math.Floor(this.Balance / StandardBalanceCostPerPoint), 0);
    }

    /// <summary>
    /// Calculates bonus points for a withdrawal operation based on balance only.
    /// </summary>
    /// <param name="amount">The withdrawal amount (not used for standard account).</param>
    /// <returns>The number of bonus points.</returns>
    protected override int CalculateWithdrawRewardPoints(decimal amount)
    {
        return (int)Math.Max(Math.Floor(this.Balance / StandardBalanceCostPerPoint), 0);
    }
}

