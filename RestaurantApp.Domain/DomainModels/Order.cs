using RestaurantApp.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Domain.DomainModels
{
    public class Order : BaseEntity
    {
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public Delivery? Delivery { get; set; }
        public DateTime OrderDate { get; set; }
        public string? Status { get; set; }
      
        public virtual ICollection<OrderItem>? OrderItems { get; set; }
      
    }
}
