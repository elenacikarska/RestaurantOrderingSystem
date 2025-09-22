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
    public class OrderItemService : IOrderItemService
    {
        private readonly IRepository<OrderItem> _orderItemRepository;

        public OrderItemService(IRepository<OrderItem> orderItemRepository)
        {
            _orderItemRepository = orderItemRepository;
        }

        public OrderItem Add(OrderItem orderItem)
        {
            return _orderItemRepository.Insert(orderItem);
        }

        public OrderItem Update(OrderItem orderItem)
        {
            return _orderItemRepository.Update(orderItem);
        }

        public OrderItem DeleteById(Guid id)
        {
            var entity = _orderItemRepository.Get(selector: x => x,
                                           predicate: x => x.Id == id);
            return _orderItemRepository.Delete(entity);
        }

        public OrderItem? GetById(Guid id)
        {
            return _orderItemRepository.Get(selector: x => x,
                                        predicate: x => x.Id == id);
        }

        public List<OrderItem> GetAll()
        {
            return _orderItemRepository.GetAll(selector: x => x).ToList();
        }

        public List<OrderItem> GetByOrderId(Guid orderId)
        {
            return _orderItemRepository.GetAll(selector: x => x,
                                           predicate: x => x.OrderId == orderId)
                                   .ToList();
        }
    }
}
