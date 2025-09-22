using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Service.Interface
{
    public interface INutritionApiService
    {
        Task<double?> GetCaloriesForItemAsync(string itemName);
    }
}
