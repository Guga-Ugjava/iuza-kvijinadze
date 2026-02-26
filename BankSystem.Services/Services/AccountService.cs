using BankSystem.EF.Entities;
using BankSystem.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Services.Services;

public class AccountService : BaseService
{
    public AccountService(BankContext context)
        : base(context)
    {
    }

    public IReadOnlyList<BankAccountFullInfoModel> GetBankAccountsFullInfo()
    {
        var result = this.Context.BankAccounts
            .Include(ba => ba.AccountOwner)
            .Include(ba => ba.CurrencyCode)
            .AsEnumerable()
            .Select(ba => new BankAccountFullInfoModel
            {
                BankAccountId = ba.Id,
                FirstName = ba.AccountOwner.FirstName,
                LastName = ba.AccountOwner.LastName,
                AccountNumber = ba.Number,
                Balance = ba.Balance,
                CurrencyCode = ba.CurrencyCode.CurrenciesCode,
                BonusPoints = ba.BonusPoints,
            })
            .ToList()
            .AsReadOnly();

        return result;
    }
}

