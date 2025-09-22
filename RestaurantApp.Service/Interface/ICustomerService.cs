using RestaurantApp.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Service.Interface
{
    public interface ICustomerService
    {
        Customer Add(Customer customer);
        Customer Update(Customer customer);
        Customer DeleteById(Guid id);

        List<Customer> GetAll();
        Customer? GetById(Guid id);
        Customer? GetByUserId(string userId);
    }
}
