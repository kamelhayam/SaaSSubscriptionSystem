# Project Documentation: SaaS Subscription & Accounting System

## 1. The Big Picture
The **SaaS Subscription & Accounting System** is a high-performance, multi-tenant backend designed for corporate entities to manage their customer base, subscription plans, and financial health. 

Unlike traditional billing systems, this platform is built on a **Double-Entry Bookkeeping Engine**. This ensures that every financial event (invoicing, payments, revenue recognition) is recorded with audit-trail precision, handling complex accounting concepts like **Deferred Revenue** (Liability) and **Earned Revenue** (Income) automatically.

### Key Value Propositions:
- **Tenant Isolation**: Each company operates in a siloed environment.
- **Financial Accuracy**: Real-time Balance Sheets and Income Statements.
- **Automation**: One-click (or cron-based) invoice generation and revenue realization.

---

## 2. System Workflow (Sequence of Operations)

The following sequence describes the typical lifecycle of a tenant within the system:

```mermaid
sequenceDiagram
    participant Admin as Tenant Admin
    participant System as SaaS System
    participant Accounting as Ledger Engine
    participant Customer as End Customer

    Note over Admin, System: Phase 1: Onboarding
    Admin->>System: Register Tenant (Create Account + Admin)
    System->>Accounting: Initialize Chart of Accounts (Cash, AR, etc.)
    
    Note over Admin, System: Phase 2: Setup
    Admin->>System: Define Subscription Plans (Price, Cycle)
    Admin->>System: Create Customer Profiles

    Note over Admin, System: Phase 3: Subscription Lifecycle
    Admin->>System: Subscribe Customer to Plan
    System->>Admin: Subscription Activated

    Note over Admin, Accounting: Phase 4: Billing (Monthly/Yearly)
    System->>System: Trigger Invoice Generation (Cron)
    System->>Accounting: Debit AR, Credit Deferred Revenue

    Note over Admin, Customer: Phase 5: Collection
    Customer->>Admin: Makes Payment
    Admin->>System: Register Payment
    System->>Accounting: Debit Cash, Credit AR

    Note over Admin, Accounting: Phase 6: Revenue Recognition
    System->>System: Trigger End-of-Month Recognition
    System->>Accounting: Debit Deferred Revenue, Credit Earned Revenue
```

---

## 3. Use Cases

### UC1: New Tenant Onboarding
- **Actor**: System Administrator / New Company
- **Goal**: Establish a new isolated environment for a company.
- **Preconditions**: Valid email and company name.
- **Main Flow**:
    1. User submits company details and admin credentials.
    2. System creates Tenant record.
    3. System initializes specialized Ledger Accounts for that tenant.
    4. System creates the first Admin User linked to that tenant.

### UC2: Monthly Billing Run
- **Actor**: Automated System (Cron)
- **Goal**: Generate revenue claims for the month.
- **Main Flow**:
    1. System identifies all active subscriptions.
    2. System generates an Invoice for each.
    3. Accounting engine records a liability (Deferred Revenue) since the service is yet to be fully rendered.

### UC3: Revenue Realization
- **Actor**: Financial Controller / System
- **Goal**: Move funds from Liability to Income.
- **Main Flow**:
    1. System calculates the portion of the subscription period that has elapsed.
    2. System moves the corresponding amount from "Deferred Revenue" to "Earned Revenue".

---

## 4. Detailed API Endpoints

### Tenants Controller
| Endpoint | Method | Input (JSON/Query) | Output |
| :--- | :--- | :--- | :--- |
| `/api/Tenants` | POST | `name`, `domain`, `adminEmail`, `adminPassword` | Tenant object + Admin details |
| `/api/Tenants` | GET | None | List of all Tenants |

### Plans Controller
| Endpoint | Method | Input (JSON/Query) | Output |
| :--- | :--- | :--- | :--- |
| `/api/Plans` | POST | `name`, `price`, `cycle` (0=Monthly, 1=Yearly) | Created Plan object |
| `/api/Plans` | GET | None | List of Tenant's Plans |
| `/api/Plans/{id}` | PUT | Updated Plan details | Updated Plan object |

### Subscriptions Controller
| Endpoint | Method | Input (JSON/Query) | Output |
| :--- | :--- | :--- | :--- |
| `/api/Subscriptions` | POST | `customerId`, `planId` | Active Subscription object |

### Invoices Controller
| Endpoint | Method | Input (JSON/Query) | Output |
| :--- | :--- | :--- | :--- |
| `/api/Invoices/generate` | POST | None | "Invoices generated successfully" |
| `/api/Invoices` | GET | None | List of Invoices |

### Payments Controller
| Endpoint | Method | Input (JSON/Query) | Output |
| :--- | :--- | :--- | :--- |
| `/api/Payments/register` | POST | `invoiceId`, `amount` | "Payment registered successfully" |

### Reports Controller
| Endpoint | Method | Input (JSON/Query) | Output |
| :--- | :--- | :--- | :--- |
| `/api/Reports/income-statement` | GET | `from` (date), `to` (date) | Total Revenue for period |
| `/api/Reports/balance-sheet` | GET | None | Assets & Liabilities Summary |

---

## 5. Implementation Notes
- **Security**: Authentication is handled via JWT. The `TenantId` is embedded as a claim in the token, which the system uses to enforce strict data isolation between corporate entities.
- **Accounting Integrity**: All transactions are atomic. If a journal entry fails, the business operation (e.g., payment registration) is rolled back.

---

## 6. Database & Infrastructure
- **Database Type**: **PostgreSQL** (hosted on Neon Serverless).
- **ORM**: Entity Framework Core 9.0.
- **Multi-tenancy Implementation**: 
    - Global Query Filters in `ApplicationDbContext` ensure that users only see data belonging to their `TenantId`.
    - `BaseEntity` automatically timestamps and tags every record with the current tenant's ID during `SaveChangesAsync`.

---

## 7. Development & Testing
- **Migrations**: To update the database schema, use the following EF Core command:
    ```powershell
    dotnet ef database update --project SaaSSubscriptionSystem.Infrastructure --startup-project SaaSSubscriptionSystem.API
    ```
- **API Documentation**: The project uses **Swagger (Swashbuckle)** for interactive API testing.
- **Authentication in Swagger**:
    1. Click the **Authorize** button in the top right.
    2. Paste your JWT token into the text box.
    3. Swagger UI will automatically handle the `Bearer ` prefix for all subsequent requests.
- **Launch URL**: The API defaults to `/swagger` upon startup.
