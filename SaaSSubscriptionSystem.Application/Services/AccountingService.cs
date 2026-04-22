using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Domain.Entities;
using SaaSSubscriptionSystem.Domain.Enums;
using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.Application.Services
{
    public class AccountingService : IAccountingService
    {
        private readonly IUnitOfWork _uow;

        public AccountingService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<JournalEntry> PostTransactionAsync(string description, string referenceId, List<(Guid accountId, decimal debit, decimal credit)> entries)
        {
            var totalDebit = entries.Sum(e => e.debit);
            var totalCredit = entries.Sum(e => e.credit);

            if (totalDebit != totalCredit)
                throw new InvalidOperationException("Transaction does not balance. Debits must equal Credits.");

            var journalEntry = new JournalEntry
            {
                Description = description,
                ReferenceId = referenceId,
                Entries = entries.Select(e => new LedgerEntry
                {
                    AccountId = e.accountId,
                    Debit = e.debit,
                    Credit = e.credit
                }).ToList()
            };

            await _uow.JournalEntries.AddAsync(journalEntry);

            foreach (var entry in entries)
            {
                var account = await _uow.Accounts.GetByIdAsync(entry.accountId);
                if (account != null)
                {
                    if (account.Type == AccountType.Asset || account.Type == AccountType.Expense)
                        account.Balance += (entry.debit - entry.credit);
                    else
                        account.Balance += (entry.credit - entry.debit);

                    _uow.Accounts.Update(account);
                }
            }

            await _uow.SaveChangesAsync();
            return journalEntry;
        }

        public async Task InitializeChartOfAccountsAsync()
        {
            if (await _uow.Accounts.AnyAsync()) return;

            var accounts = new List<Account>
            {
                new() { Name = "Cash", Code = "1000", Type = AccountType.Asset },
                new() { Name = "Accounts Receivable", Code = "1100", Type = AccountType.Asset },
                new() { Name = "Deferred Revenue", Code = "2000", Type = AccountType.Liability },
                new() { Name = "Earned Revenue", Code = "4000", Type = AccountType.Revenue }
            };

            await _uow.Accounts.AddRangeAsync(accounts);
            await _uow.SaveChangesAsync();
        }
    }
}
