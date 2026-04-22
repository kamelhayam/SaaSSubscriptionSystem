using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Domain.Entities;
using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _uow;

        public CustomerService(IUnitOfWork uow) => _uow = uow;

        public async Task<Customer> CreateAsync(string name, string email)
        {
            var customer = new Customer { Name = name, Email = email };
            await _uow.Customers.AddAsync(customer);
            await _uow.SaveChangesAsync();
            return customer;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync() =>
            await _uow.Customers.GetAllAsync();

        public async Task<Customer?> UpdateAsync(Guid id, string name, string email)
        {
            var customer = await _uow.Customers.GetByIdAsync(id);
            if (customer == null) return null;
            customer.Name = name;
            customer.Email = email;
            _uow.Customers.Update(customer);
            await _uow.SaveChangesAsync();
            return customer;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var customer = await _uow.Customers.GetByIdAsync(id);
            if (customer == null) return false;
            _uow.Customers.Remove(customer);
            await _uow.SaveChangesAsync();
            return true;
        }
    }
}
