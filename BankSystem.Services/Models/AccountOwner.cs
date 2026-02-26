using System.Collections.ObjectModel;
using BankSystem.Services.Helpers;
using BankSystem.Services.Models.Accounts;

namespace BankSystem.Services.Models;

/// <summary>
/// Represents a bank account owner.
/// </summary>
public sealed class AccountOwner
{
    private readonly string firstName;
    private readonly string lastName;
    private readonly string email;
    private readonly Collection<BankAccount> accounts;

    /// <summary>
    /// Initializes a new instance of the <see cref="AccountOwner"/> class.
    /// </summary>
    /// <param name="firstName">The first name of the account owner.</param>
    /// <param name="lastName">The last name of the account owner.</param>
    /// <param name="email">The email address of the account owner.</param>
    /// <exception cref="ArgumentException">Thrown when firstName or lastName is empty, or email is invalid.</exception>
    public AccountOwner(string firstName, string lastName, string email)
    {
        VerifyString(firstName, nameof(firstName));
        VerifyString(lastName, nameof(lastName));

        if (!email.IsEmailValid())
        {
            throw new ArgumentException("Invalid email format.", nameof(email));
        }

        this.firstName = firstName;
        this.lastName = lastName;
        this.email = email;
        this.accounts = new Collection<BankAccount>();
    }

    /// <summary>
    /// Gets the first name of the account owner.
    /// </summary>
    public string FirstName => this.firstName;

    /// <summary>
    /// Gets the last name of the account owner.
    /// </summary>
    public string LastName => this.lastName;

    /// <summary>
    /// Gets the email address of the account owner.
    /// </summary>
    public string Email => this.email;

    /// <summary>
    /// Adds a bank account to the account owner's collection of accounts.
    /// </summary>
    /// <param name="account">The bank account to add.</param>
    public void Add(BankAccount account)
    {
        if (account != null && !this.accounts.Contains(account))
        {
            this.accounts.Add(account);
        }
    }

    /// <summary>
    /// Gets the collection of bank accounts owned by this account owner.
    /// </summary>
    /// <returns>A read-only collection of bank accounts.</returns>
    public IReadOnlyCollection<BankAccount> Accounts()
    {
        return new ReadOnlyCollection<BankAccount>(this.accounts);
    }

    /// <summary>
    /// Returns a string representation of the account owner.
    /// </summary>
    /// <returns>A string in the format "FirstName LastName, Email."</returns>
    public override string ToString()
    {
        return $"{this.firstName} {this.lastName}, {this.email}.";
    }

    /// <summary>
    /// Verifies that a string is not null or empty.
    /// </summary>
    /// <param name="value">The string to verify.</param>
    /// <param name="paramName">The name of the parameter.</param>
    /// <exception cref="ArgumentException">Thrown when the string is null or empty.</exception>
    private static void VerifyString(string value, string paramName)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException($"{paramName} cannot be null or empty.", paramName);
        }
    }
}

