using BankSystem.EF.Entities;
using BankSystem.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Services.Services;

public class OwnerService : BaseService
{
    public OwnerService(BankContext context)
        : base(context)
    {
    }

    public IReadOnlyList<AccountOwnerTotalBalanceModel> GetAccountOwnersTotalBalance()
    {
        var result = this.Context.AccountOwners
            .Include(o => o.BankAccounts)
            .ThenInclude(ba => ba.CurrencyCode)
            .AsEnumerable()
            .SelectMany(owner =>
                owner.BankAccounts.GroupBy(ba => ba.CurrencyCode.CurrenciesCode)
                    .Select(g => new AccountOwnerTotalBalanceModel
                    {
                        AccountOwnerId = owner.Id,
                        FirstName = owner.FirstName,
                        LastName = owner.LastName,
                        CurrencyCode = g.Key,
                        Total = (decimal)g.Sum(ba => (double)ba.Balance),
                    }))
            .OrderByDescending(m => m.Total)
            .ToList()
            .AsReadOnly();

        return result;
    }
}
