using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts;

/// <summary>
/// Represents a silver bank account with enhanced rewards.
/// </summary>
public class SilverAccount : BankAccount
{
    private const decimal SilverDepositCostPerPoint = 5;
    private const decimal SilverWithdrawCostPerPoint = 2;
    private const decimal SilverBalanceCostPerPoint = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="SilverAccount"/> class.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="uniqueNumberGenerator">The unique number generator for account numbers.</param>
    public SilverAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
        : base(owner, currencyCode, uniqueNumberGenerator)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SilverAccount"/> class.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="numberGenerator">The function to generate account numbers.</param>
    public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
        : base(owner, currencyCode, numberGenerator)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SilverAccount"/> class with an initial balance.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="uniqueNumberGenerator">The unique number generator for account numbers.</param>
    /// <param name="initialBalance">The initial balance for the account.</param>
    public SilverAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
        : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SilverAccount"/> class with an initial balance.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="numberGenerator">The function to generate account numbers.</param>
    /// <param name="initialBalance">The initial balance for the account.</param>
    public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
        : base(owner, currencyCode, numberGenerator, initialBalance)
    {
    }

    /// <summary>
    /// Gets the overdraft limit. For silver accounts, it is 2 times the bonus points.
    /// </summary>
    public override decimal Overdraft => 2 * this.BonusPoints;

    /// <summary>
    /// Calculates bonus points for a deposit operation based on balance and deposit amount.
    /// </summary>
    /// <param name="amount">The deposit amount.</param>
    /// <returns>The number of bonus points.</returns>
    protected override int CalculateDepositRewardPoints(decimal amount)
    {
        return (int)Math.Max(Math.Floor((this.Balance / SilverBalanceCostPerPoint) + (amount / SilverDepositCostPerPoint)), 0);
    }

    /// <summary>
    /// Calculates bonus points for a withdrawal operation based on balance and withdrawal amount.
    /// </summary>
    /// <param name="amount">The withdrawal amount.</param>
    /// <returns>The number of bonus points.</returns>
    protected override int CalculateWithdrawRewardPoints(decimal amount)
    {
        return (int)Math.Max(Math.Floor((this.Balance / SilverBalanceCostPerPoint) + (amount / SilverWithdrawCostPerPoint)), 0);
    }
}

