using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Domain.DomainModels;
using RestaurantApp.Repository;
using RestaurantApp.Service.Implementation;
using RestaurantApp.Service.Interface;
using RestaurantApp.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantApp.Web.Controllers
{
    public class MenuItemsController : Controller
    {
        private readonly IMenuItemService _menuItemService;
        private readonly INutritionApiService _nutritionApiService;

        public MenuItemsController(IMenuItemService menuItemService, INutritionApiService nutritionApiService)
        {
            _menuItemService = menuItemService;
            _nutritionApiService = nutritionApiService;
        }

        // GET: MenuItems
        public IActionResult Index()
        {
            return View(_menuItemService.GetAll());
        }

        // GET: MenuItems/Details/5
        public IActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menuItem = _menuItemService.GetById(id.Value);
            if (menuItem == null)
            {
                return NotFound();
            }

            return View(menuItem);
        }

        // GET: MenuItems/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MenuItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Create([Bind("Name,Description,Price,Calories,Id")] MenuItem menuItem)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _menuItemService.Add(menuItem);
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(menuItem);
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Price")] MenuItem menuItem)
        {
            if (ModelState.IsValid)
            {
                var calories = await _nutritionApiService.GetCaloriesForItemAsync(menuItem.Name);
                Console.WriteLine($"API Calories for {menuItem.Name} = {calories}");

                menuItem.Calories = calories ?? 0;

                
                _menuItemService.Add(menuItem);

                return RedirectToAction(nameof(Index));
            }

            return View(menuItem);
        }


        // GET: MenuItems/Edit/5
        public IActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menuItem = _menuItemService.GetById(id.Value);
            if (menuItem == null)
            {
                return NotFound();
            }
            return View(menuItem);
        }

        // POST: MenuItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, [Bind("Name,Description,Price,Calories,Id")] MenuItem menuItem)
        {
            if (id != menuItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _menuItemService.Update(menuItem);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MenuItemExists(menuItem.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(menuItem);
        }

        // GET: MenuItems/Delete/5
        public IActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menuItem = _menuItemService.GetById(id.Value);
            if (menuItem == null)
            {
                return NotFound();
            }

            return View(menuItem);
        }

        // POST: MenuItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _menuItemService.DeleteById(id);
            return RedirectToAction(nameof(Index));
        }

        private bool MenuItemExists(Guid id)
        {
            return _menuItemService.GetById(id) == null ? false : true;
        }
    }
}
