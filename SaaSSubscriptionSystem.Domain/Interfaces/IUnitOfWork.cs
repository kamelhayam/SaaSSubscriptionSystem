using SaaSSubscriptionSystem.Domain.Entities;

namespace SaaSSubscriptionSystem.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Tenant> Tenants { get; }
        IRepository<User> Users { get; }
        IRepository<Customer> Customers { get; }
        IRepository<Plan> Plans { get; }
        IRepository<Subscription> Subscriptions { get; }
        IRepository<Invoice> Invoices { get; }
        IRepository<Payment> Payments { get; }
        IRepository<Account> Accounts { get; }
        IRepository<JournalEntry> JournalEntries { get; }
        IRepository<LedgerEntry> LedgerEntries { get; }
        Task<int> SaveChangesAsync();
    }
}
