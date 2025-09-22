using Microsoft.EntityFrameworkCore;
using RestaurantApp.Domain.DomainModels;
using RestaurantApp.Repository;
using RestaurantApp.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Service.Implementation
{

    public class CustomerService : ICustomerService
    {

        private readonly IRepository<Customer> _customerRepository;

        public CustomerService(IRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
        }
        public Customer Add(Customer customer)
        {
            customer.Id = Guid.NewGuid();
            return _customerRepository.Insert(customer);
        }

        public Customer DeleteById(Guid id)
        {
            var customer = _customerRepository.Get(selector: x => x,
                                                predicate: x => x.Id == id);
            return _customerRepository.Delete(customer);
        }

        public List<Customer> GetAll()
        {
            return _customerRepository.GetAll(
                selector: x => x,
                include: q => q.Include(c => c.User)   
            ).ToList();
        }


        public Customer? GetById(Guid id)
        {
            return _customerRepository.Get(
                selector: x => x,
                predicate: x => x.Id == id,
                include: q => q.Include(c => c.User)
            );
        }


        public Customer? GetByUserId(string userId)
        {
            return _customerRepository.Get(selector: x => x,
                                           predicate: x => x.UserId == userId);
        }

        public Customer Update(Customer customer)
        {
            return _customerRepository.Update(customer);
        }
    }
}
