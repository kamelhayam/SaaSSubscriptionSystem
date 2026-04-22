using SaaSSubscriptionSystem.Domain.Entities;

namespace SaaSSubscriptionSystem.Application.Interfaces
{
    public interface IAuthService
    {
        Task<(Tenant tenant, User admin, string token)> RegisterAsync(string companyName, string domain, string adminEmail, string adminPassword);
        Task<(User user, string token)?> LoginAsync(string email, string password);
    }

    public interface ICustomerService
    {
        Task<Customer> CreateAsync(string name, string email);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer?> UpdateAsync(Guid id, string name, string email);
        Task<bool> DeleteAsync(Guid id);
    }

    public interface IPlanService
    {
        Task<Plan> CreateAsync(string name, decimal price, Domain.Enums.BillingCycle cycle);
        Task<IEnumerable<Plan>> GetAllAsync();
        Task<Plan?> UpdateAsync(Guid id, string name, decimal price, Domain.Enums.BillingCycle cycle);
        Task<bool> DeleteAsync(Guid id);
    }

    public interface ISubscriptionService
    {
        Task<Subscription> CreateSubscriptionAsync(Guid customerId, Guid planId);
    }

    public interface IAccountingService
    {
        Task<JournalEntry> PostTransactionAsync(string description, string referenceId, List<(Guid accountId, decimal debit, decimal credit)> entries);
        Task InitializeChartOfAccountsAsync();
    }

    public interface IBillingService
    {
        Task GenerateInvoicesAsync();
        Task RegisterPaymentAsync(Guid invoiceId, decimal amount);
    }

    public interface IRevenueRecognitionService
    {
        Task RecognizeRevenueAsync();
    }

    public interface IReportService
    {
        Task<object> GetIncomeStatementAsync(DateTime? from, DateTime? to);
        Task<object> GetBalanceSheetAsync();
    }

    public interface IInvoiceQueryService
    {
        Task<IEnumerable<Invoice>> GetAllAsync();
    }

    public interface IPaymentQueryService
    {
        Task<IEnumerable<Payment>> GetAllAsync();
    }

    public interface IAccountQueryService
    {
        Task<IEnumerable<Account>> GetAccountsAsync();
        Task<IEnumerable<JournalEntry>> GetJournalEntriesAsync();
    }

    public interface ITenantQueryService
    {
        Task<IEnumerable<Tenant>> GetAllAsync();
    }
}
