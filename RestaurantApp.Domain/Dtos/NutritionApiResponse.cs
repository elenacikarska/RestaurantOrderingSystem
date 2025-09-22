using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Domain.Dtos
{
    public class NutritionApiResponse
    {
        public List<NutritionItem>? items { get; set; }
    }
}
