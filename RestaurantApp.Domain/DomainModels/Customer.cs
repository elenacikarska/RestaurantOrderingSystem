using RestaurantApp.Domain.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Domain.DomainModels
{
    public class Customer : BaseEntity
    {
        public string? Name { get; set; }
        public string? Email { get; set; }

        public string? UserId { get; set; }
        public RestaurantIdentityUser? User { get; set; }
        public virtual ICollection<Order>? Orders { get; set; }
    }
}
