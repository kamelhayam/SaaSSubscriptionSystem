# SaaS Subscription System (Multi-Tenant)

A robust backend for subscription management and automated billing, built with ASP.NET Core 9 and PostgreSQL. This system implements double-entry bookkeeping principles for correct revenue recognition.

## Key Features

- **Multi-Tenancy**: Complete data isolation between corporate tenants using EF Core Global Query Filters.
- **Double-Entry Bookkeeping**: 
  - Every transaction is recorded with balanced Debits and Credits.
  - Automated ledger updates for Invoicing, Payments, and Revenue Recognition.
- **Subscription Management**: 
  - Full CRUD for Plans and Customers.
  - Linking customers to subscription plans.
- **Automated Billing**:
  - Scheduled (simulated) invoice generation.
  - Payment tracking against invoices.
- **Financial Reporting**:
  - **Income Statement**: Tracking earned revenue over time.
  - **Balance Sheet**: Real-time view of Assets (Cash, AR) and Liabilities (Deferred Revenue).

## Architecture

### 1. Data Isolation (Multi-Tenancy)
The system uses a `BaseEntity` that includes a `TenantId`. The `ApplicationDbContext` applies a global filter on all entities inheriting from `BaseEntity`. The current tenant is identified automatically from the **TenantId claim** embedded within the JWT token of the authenticated user.

### 2. Accounting Engine
We follow the standard accounting logic:
- **Invoice Issued**: `Debit Accounts Receivable (+Asset)`, `Credit Deferred Revenue (+Liability)`.
- **Payment Received**: `Debit Cash (+Asset)`, `Credit Accounts Receivable (-Asset)`.
- **Revenue Recognition**: `Debit Deferred Revenue (-Liability)`, `Credit Earned Revenue (+Revenue)`.

## API Documentation

### Tenant Management
- `POST /api/Tenants`: Register a new company and its admin user.
- `GET /api/Tenants`: List all tenants.

### Billing & Subscriptions
- `POST /api/Subscriptions`: Subscribe a customer to a plan.
- `POST /api/Invoices/generate`: Generate monthly invoices for all active subscriptions.
- `POST /api/Payments/register`: Record a payment for an invoice.

### Financials
- `GET /api/Accounting/journal`: View the full audit trail of journal entries.
- `GET /api/Reports/income-statement`: View revenue for a specific period.
- `GET /api/Reports/balance-sheet`: View current financial position.

## Getting Started

### Prerequisites
- .NET 9 SDK
- PostgreSQL (Local or [Neon.tech](https://neon.tech))

### Local Setup
1. Clone the repository.
2. Update the connection string in `appsettings.json` with your PostgreSQL credentials.
3. Apply migrations to set up the database:
   ```powershell
   dotnet ef database update --project SaaSSubscriptionSystem.Infrastructure --startup-project SaaSSubscriptionSystem.API
   ```
4. Run the project: `dotnet run --project SaaSSubscriptionSystem.API`.

### Testing the Flow
1. **Register/Login**: Use `POST /api/Auth/register` to create a tenant and receive a JWT token.
2. **Authenticate**: Click the **Authorize** button in Swagger and paste your token.
3. **Create Plan & Customer**.
4. **Subscribe Customer**.
5. **Generate Invoice** -> Check Balance Sheet (Deferred Revenue increases).
6. **Register Payment** -> Check Balance Sheet (Cash increases, AR decreases).
7. **Recognize Revenue** -> Check Income Statement (Revenue becomes visible).

---
*For detailed system workflows and sequence diagrams, see [documentation.md](./documentation.md).*
