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
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;

        public OrderService(IRepository<Order> orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public Order Add(Order order)
        {
            order.Id = Guid.NewGuid();
            order.OrderDate = DateTime.Now;
            order.Status = "Pending";
            order.OrderItems = new List<OrderItem>();

            return _orderRepository.Insert(order);
        }

        public void ConfirmDelivery(Guid orderId)
        {
            var order = _orderRepository.Get(selector: x => x,
                                             predicate: x => x.Id == orderId);

            if (order != null)
            {
                order.Status = "Delivered";
                _orderRepository.Update(order);
            }
        }
 

        public Order DeleteById(Guid id)
        {
            var order = _orderRepository.Get(selector: x => x,
                                            predicate: x => x.Id == id);
            return _orderRepository.Delete(order);
        }

        public List<Order> GetAll()
        {
            return _orderRepository.GetAll(
            selector: o => o,
            include: q => q
                .Include(o => o.Customer)
                .Include(o => o.Delivery)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)).ToList();
        }

        public List<Order> GetByCustomerId(Guid customerId)
        {
            return _orderRepository.GetAll(selector: x => x,
                                           predicate: x => x.CustomerId == customerId)
                                   .ToList();
        }

        public Order? GetById(Guid id)
        {
            //return _orderRepository.Get(selector: x => x,
            //                            predicate: x => x.Id == id);
            return _orderRepository.Get(
            selector: o => o,
            predicate: o => o.Id == id,
            include: q => q
                .Include(o => o.Customer)
                .Include(o => o.Delivery)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
        );
        }

        public Order Update(Order order)
        {
            return _orderRepository.Update(order);
        }
    }
}
