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
    public class DeliveryService : IDeliveryService
    {
        private readonly IRepository<Delivery> _deliveryRepository;

        public DeliveryService(IRepository<Delivery> deliveryRepository)
        {
            _deliveryRepository = deliveryRepository;
        }
        public Delivery Add(Delivery delivery)
        {
            delivery.Id = Guid.NewGuid();
            return _deliveryRepository.Insert(delivery);
        }
        public Delivery DeleteById(Guid Id)
        {
            var delivery = _deliveryRepository.Get(x => x, predicate: x => x.Id == Id);
            return _deliveryRepository.Delete(delivery);
        }

        public List<Delivery> GetAll()
        {
            return _deliveryRepository.GetAll(
                selector: o => o,
                include: q => q.Include(o => o.Order)
            ).ToList();
        }

        public Delivery? GetById(Guid Id)
        {
            return _deliveryRepository.Get(
                selector: x => x,
                predicate: x => x.Id == Id,
                include: q => q.Include(d => d.Order)
            );
        }


        public void MarkAsDelivered(Guid id)
        {
            var delivery = _deliveryRepository.Get(x => x, d => d.Id == id);
            if (delivery != null)
            {
                delivery.IsDelivered = true;
                _deliveryRepository.Update(delivery);
            }
        }

        public Delivery Update(Delivery delivery)
        {
            return _deliveryRepository.Update(delivery);
        }
    }
}
