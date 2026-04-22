using SaaSSubscriptionSystem.Domain.Entities;
using SaaSSubscriptionSystem.Domain.Interfaces;
using SaaSSubscriptionSystem.Infrastructure.Data;

namespace SaaSSubscriptionSystem.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Tenants = new Repository<Tenant>(context);
            Users = new Repository<User>(context);
            Customers = new Repository<Customer>(context);
            Plans = new Repository<Plan>(context);
            Subscriptions = new Repository<Subscription>(context);
            Invoices = new Repository<Invoice>(context);
            Payments = new Repository<Payment>(context);
            Accounts = new Repository<Account>(context);
            JournalEntries = new Repository<JournalEntry>(context);
            LedgerEntries = new Repository<LedgerEntry>(context);
        }

        public IRepository<Tenant> Tenants { get; }
        public IRepository<User> Users { get; }
        public IRepository<Customer> Customers { get; }
        public IRepository<Plan> Plans { get; }
        public IRepository<Subscription> Subscriptions { get; }
        public IRepository<Invoice> Invoices { get; }
        public IRepository<Payment> Payments { get; }
        public IRepository<Account> Accounts { get; }
        public IRepository<JournalEntry> JournalEntries { get; }
        public IRepository<LedgerEntry> LedgerEntries { get; }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
