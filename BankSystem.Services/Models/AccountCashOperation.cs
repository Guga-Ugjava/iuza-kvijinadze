namespace BankSystem.Services.Models;

/// <summary>
/// Represents a cash operation on a bank account.
/// </summary>
public class AccountCashOperation
{
    private readonly decimal amount;
    private readonly DateTime date;
    private readonly string note;

    /// <summary>
    /// Initializes a new instance of the <see cref="AccountCashOperation"/> class.
    /// </summary>
    /// <param name="amount">The amount of the operation.</param>
    /// <param name="date">The date and time of the operation.</param>
    /// <param name="note">A note describing the operation.</param>
    public AccountCashOperation(decimal amount, DateTime date, string note)
    {
        this.amount = amount;
        this.date = date;
        this.note = note;
    }

    /// <summary>
    /// Gets the amount of the operation.
    /// </summary>
    public decimal Amount => this.amount;

    /// <summary>
    /// Gets the date and time of the operation.
    /// </summary>
    public DateTime Date => this.date;

    /// <summary>
    /// Gets the note describing the operation.
    /// </summary>
    public string Note => this.note;

    /// <summary>
    /// Determines whether this operation is a debit (withdrawal).
    /// </summary>
    /// <returns>true if the amount is negative; otherwise, false.</returns>
    public bool IsDebit()
    {
        return this.amount < 0;
    }

    /// <summary>
    /// Determines whether this operation is a credit (deposit).
    /// </summary>
    /// <returns>true if the amount is positive; otherwise, false.</returns>
    public bool IsCredit()
    {
        return this.amount > 0;
    }

    public override string ToString()
    {
        string operationType = this.IsDebit() ? "Debited from account" : "Credited to account";
        return $"{this.date:MM/dd/yyyy HH:mm:ss} {this.note} : {operationType} {this.amount}.";
    }
}

