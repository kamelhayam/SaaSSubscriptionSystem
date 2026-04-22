using SaaSSubscriptionSystem.Domain.Enums;

namespace SaaSSubscriptionSystem.Domain.Entities
{
    public class Account : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public AccountType Type { get; set; }
        public decimal Balance { get; set; }
    }

    public class JournalEntry : BaseEntity
    {
        public DateTime EntryDate { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = string.Empty;
        public string ReferenceId { get; set; } = string.Empty;
        public ICollection<LedgerEntry> Entries { get; set; } = new List<LedgerEntry>();
    }

    public class LedgerEntry : BaseEntity
    {
        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public Guid JournalEntryId { get; set; }
        public JournalEntry JournalEntry { get; set; } = null!;
    }
}
