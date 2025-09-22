using RestaurantApp.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Service.Interface
{
    public interface IOrderService
    {
        Order Add(Order order);
        Order Update(Order order);
        Order DeleteById(Guid id);

        List<Order> GetAll();
        Order? GetById(Guid id);
        List<Order> GetByCustomerId(Guid customerId);

        void ConfirmDelivery(Guid orderId);
    }
}
