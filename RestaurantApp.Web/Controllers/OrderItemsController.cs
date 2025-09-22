using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Domain.DomainModels;
using RestaurantApp.Repository;
using RestaurantApp.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantApp.Web.Controllers
{
    public class OrderItemsController : Controller
    {
        private readonly IOrderItemService _orderItemService;
        private readonly IMenuItemService _menuItemService;

        public OrderItemsController(IOrderItemService orderItemService, IMenuItemService menuItemService)
        {
            _orderItemService = orderItemService;
            _menuItemService = menuItemService;
        }


        // GET: OrderItems
        public IActionResult Index()
        {
            return View(_orderItemService.GetAll());
        }

        // GET: OrderItems/Details/5
        public IActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = _orderItemService.GetById(id.Value);
            if (orderItem == null)
            {
                return NotFound();
            }

            return View(orderItem);
        }

        // GET: OrderItems/Create
        public IActionResult Create(Guid orderId)
        {
            ViewData["OrderId"] = orderId;
            ViewData["MenuItemId"] = new SelectList(_menuItemService.GetAll(), "Id", "Name");
            return View();
        }

        // POST: OrderItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("OrderId,MenuItemId,Quantity,Id")] OrderItem orderItem)
        {
            if (ModelState.IsValid)
            {
                orderItem.Id = Guid.NewGuid(); 
                orderItem.MenuItem = null;
                _orderItemService.Add(orderItem);
                return RedirectToAction("Details", "Orders", new { id = orderItem.OrderId });
            }
            ViewData["MenuItemId"] = new SelectList(_menuItemService.GetAll(), "Id", "Name", orderItem.MenuItemId);
            return View(orderItem);
        }

        // GET: OrderItems/Edit/5
        public IActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = _orderItemService.GetById(id.Value);
            if (orderItem == null)
            {
                return NotFound();
            }
            //ViewData["MenuItemId"] = new SelectList(_context.MenuItems, "Id", "Id", orderItem.MenuItemId);
            //ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Id", orderItem.OrderId);
            return View(orderItem);
        }

        // POST: OrderItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, [Bind("OrderId,MenuItemId,Quantity,Id")] OrderItem orderItem)
        {
            if (id != orderItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _orderItemService.Update(orderItem);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderItemExists(orderItem.Id))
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
            //ViewData["MenuItemId"] = new SelectList(_context.MenuItems, "Id", "Id", orderItem.MenuItemId);
            //ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Id", orderItem.OrderId);
            return View(orderItem);
        }

        // GET: OrderItems/Delete/5
        public IActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = _orderItemService.GetById(id.Value);
            if (orderItem == null)
            {
                return NotFound();
            }

            return View(orderItem);
        }

        // POST: OrderItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _orderItemService.DeleteById(id);
            return RedirectToAction(nameof(Index));
        }

        private bool OrderItemExists(Guid id)
        {
            return _orderItemService.GetById(id) == null ? false : true;
        }
    }
}
