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
    public class MenuItemService : IMenuItemService
    {
        private readonly IRepository<MenuItem> _menuItemRepository;

        public MenuItemService(IRepository<MenuItem> menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }
        public MenuItem Add(MenuItem menuItem)
        {
            menuItem.Id = Guid.NewGuid();
            return _menuItemRepository.Insert(menuItem);
        }

        public MenuItem DeleteById(Guid Id)
        {
            var menuItem = _menuItemRepository.Get(x => x, predicate: x => x.Id == Id);
            return _menuItemRepository.Delete(menuItem);
        }

        public List<MenuItem> GetAll()
        {
            return _menuItemRepository.GetAll(x => x).ToList();
        }

        public MenuItem? GetById(Guid Id)
        {
            return _menuItemRepository.Get(x => x, predicate: x => x.Id == Id);
        }

        public string GetCalorieLabel(double calories)
        {
            if (calories < 200) return "Low Calorie";
            if (calories < 500) return "Medium Calorie";
            return "High Calorie";
        }

        public MenuItem Update(MenuItem menuItem)
        {
            return _menuItemRepository.Update(menuItem);
        }
    }
}
