using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Domain.DomainModels
{
    public class MenuItem : BaseEntity
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public double? Calories { get; set; }
        public virtual ICollection<OrderItem>? OrderItems { get; set; }
    }
}
