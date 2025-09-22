using RestaurantApp.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Service.Interface
{
    public interface IDeliveryService
    {
        List<Delivery> GetAll();
        Delivery? GetById(Guid Id);
        Delivery Update(Delivery delivery);
        Delivery DeleteById(Guid Id);
        Delivery Add(Delivery delivery);
        void MarkAsDelivered(Guid id);
    }
}
