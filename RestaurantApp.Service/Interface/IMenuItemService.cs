using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantApp.Domain.DomainModels;

namespace RestaurantApp.Service.Interface
{
    public interface IMenuItemService
    {
        List<MenuItem> GetAll();
        MenuItem? GetById(Guid Id);
        MenuItem Update(MenuItem menuItem);
        MenuItem DeleteById(Guid Id);
        MenuItem Add(MenuItem menuItem);
        string GetCalorieLabel(double calories);
    }
}
