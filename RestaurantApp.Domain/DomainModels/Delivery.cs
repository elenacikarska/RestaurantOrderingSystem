using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Domain.DomainModels
{
    public class Delivery : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order? Order { get; set; }
        public DateTime? EstimatedTime { get; set; }
        public bool IsDelivered { get; set; } = false;
       
        
    }
}
