using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Domain.DomainModels;
using RestaurantApp.Service.Interface;
using RestaurantApp.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantApp.Web.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;
        private readonly IMenuItemService _menuItemService;
        private readonly IDeliveryService _deliveryService;

        public OrdersController(IOrderService orderService, ICustomerService customerService, IMenuItemService menuItemService, IDeliveryService deliveryService)
        {
            _orderService = orderService;
            _customerService = customerService;
            _menuItemService = menuItemService;
            _deliveryService = deliveryService;
        }

        // GET: Orders
        public IActionResult Index()
        {
            var orders = _orderService.GetAll(); 
            return View(orders);
        }

        // GET: Orders/Details/5
        public IActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = _orderService.GetById(id.Value);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_customerService.GetAll(), "Id", "Name");
            return View();
        }

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CustomerId,OrderDate,Status,Id")] Order order)
        {
            if (ModelState.IsValid)
            {
                _orderService.Add(order);
                var delivery = new Delivery
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    EstimatedTime = DateTime.Now.AddMinutes(30),
                    IsDelivered = false
                };

                _deliveryService.Add(delivery);
                return RedirectToAction(nameof(Index));
            }
           

            return View(order);
        }

        // GET: Orders/Edit/5
        public IActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = _orderService.GetById(id.Value);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_customerService.GetAll(), "Id", "Name", order.CustomerId);

            ViewData["StatusList"] = new SelectList(new List<string> { "Pending", "In Progress", "Delivered" }, order.Status);
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, [Bind("CustomerId,OrderDate,Status,Id")] Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _orderService.Update(order);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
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
            return View(order);
        }

        // GET: Orders/Delete/5
        public IActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = _orderService.GetById(id.Value);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _orderService.DeleteById(id);
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(Guid id)
        {
            return _orderService.GetById(id) == null ? false : true;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelivery(Guid id)
        {
            _orderService.ConfirmDelivery(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult MarkAsDelivered(Guid id)
        {
            _deliveryService.MarkAsDelivered(id);

            return RedirectToAction("Index");
            // ili ako sakas da te vrati vo Details na Orders:
            // var delivery = _deliveryService.Get(id);
            // return RedirectToAction("Details", "Orders", new { id = delivery.OrderId });
        }
    }

}
