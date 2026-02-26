using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts;

/// <summary>
/// Represents a gold bank account with premium rewards.
/// </summary>
public class GoldAccount : BankAccount
{
    private const decimal GoldDepositCostPerPoint = 10;
    private const decimal GoldWithdrawCostPerPoint = 5;
    private const decimal GoldBalanceCostPerPoint = 5;

    /// <summary>
    /// Initializes a new instance of the <see cref="GoldAccount"/> class.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="uniqueNumberGenerator">The unique number generator for account numbers.</param>
    public GoldAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
        : base(owner, currencyCode, uniqueNumberGenerator)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GoldAccount"/> class.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="numberGenerator">The function to generate account numbers.</param>
    public GoldAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
        : base(owner, currencyCode, numberGenerator)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GoldAccount"/> class with an initial balance.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="uniqueNumberGenerator">The unique number generator for account numbers.</param>
    /// <param name="initialBalance">The initial balance for the account.</param>
    public GoldAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
        : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GoldAccount"/> class with an initial balance.
    /// </summary>
    /// <param name="owner">The account owner.</param>
    /// <param name="currencyCode">The currency code for the account.</param>
    /// <param name="numberGenerator">The function to generate account numbers.</param>
    /// <param name="initialBalance">The initial balance for the account.</param>
    public GoldAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
        : base(owner, currencyCode, numberGenerator, initialBalance)
    {
    }

    /// <summary>
    /// Gets the overdraft limit. For gold accounts, it is 3 times the bonus points.
    /// </summary>
    public override decimal Overdraft => 3 * this.BonusPoints;

    /// <summary>
    /// Calculates bonus points for a deposit operation based on balance and deposit amount using ceiling.
    /// </summary>
    /// <param name="amount">The deposit amount.</param>
    /// <returns>The number of bonus points.</returns>
    protected override int CalculateDepositRewardPoints(decimal amount)
    {
        return (int)Math.Max(Math.Ceiling((this.Balance / GoldBalanceCostPerPoint) + (amount / GoldDepositCostPerPoint)), 0);
    }

    /// <summary>
    /// Calculates bonus points for a withdrawal operation based on balance and withdrawal amount using ceiling.
    /// </summary>
    /// <param name="amount">The withdrawal amount.</param>
    /// <returns>The number of bonus points.</returns>
    protected override int CalculateWithdrawRewardPoints(decimal amount)
    {
        return (int)Math.Max(Math.Ceiling((this.Balance / GoldBalanceCostPerPoint) + (amount / GoldWithdrawCostPerPoint)), 0);
    }
}

