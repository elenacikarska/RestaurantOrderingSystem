using RestaurantApp.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Service.Interface
{
    public interface IOrderItemService
    {
        OrderItem Add(OrderItem orderItem);
        OrderItem Update(OrderItem orderItem);
        OrderItem DeleteById(Guid id);
        OrderItem? GetById(Guid id);
        List<OrderItem> GetAll();
        List<OrderItem> GetByOrderId(Guid orderId);
    }
}
