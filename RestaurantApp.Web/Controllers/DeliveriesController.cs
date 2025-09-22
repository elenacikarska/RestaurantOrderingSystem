using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Domain.DomainModels;
using RestaurantApp.Service.Implementation;
using RestaurantApp.Service.Interface;
using RestaurantApp.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantApp.Web.Controllers
{
    public class DeliveriesController : Controller
    {
        private readonly IDeliveryService _deliveryService;
        private readonly IOrderService _orderService;
        public DeliveriesController(IDeliveryService deliveryService, IOrderService orderService)
        {
            _deliveryService = deliveryService;
            _orderService = orderService;
        }

        // GET: Deliveries
        public IActionResult Index()
        {
            return View(_deliveryService.GetAll());
        }

        // GET: Deliveries/Details/5
        public IActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var delivery = _deliveryService.GetById(id.Value);
            if (delivery == null)
            {
                return NotFound();
            }

            return View(delivery);
        }

        // GET: Deliveries/Create
        public IActionResult Create()
        {
            var ordersWithoutDelivery = _orderService.GetAll()
                .Where(o => o.Delivery == null) // assuming navigation property
                .ToList();

            ViewData["OrderId"] = new SelectList(ordersWithoutDelivery, "Id", "Id");
            return View();
        }


        // POST: Deliveries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("OrderId,EstimatedTime,isDelivered,Id")] Delivery delivery)
        {
            if (ModelState.IsValid)
            {
                delivery.IsDelivered = false;
                _deliveryService.Add(delivery);
                return RedirectToAction(nameof(Index));
            }
            return View(delivery);
        }

        // GET: Deliveries/Edit/5
        public IActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var delivery = _deliveryService.GetById(id.Value);
            if (delivery == null)
            {
                return NotFound();
            }
            return View(delivery);
        }

        // POST: Deliveries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, [Bind("OrderId,EstimatedTime,isDelivered,Id")] Delivery delivery)
        {
            if (id != delivery.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _deliveryService.Update(delivery);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DeliveryExists(delivery.Id))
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
            return View(delivery);
        }

        // GET: Deliveries/Delete/5
        public IActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var delivery = _deliveryService.GetById(id.Value);
            if (delivery == null)
            {
                return NotFound();
            }

            return View(delivery);
        }

        // POST: Deliveries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _deliveryService.DeleteById(id);
            return RedirectToAction(nameof(Index));
        }

        private bool DeliveryExists(Guid id)
        {
            return _deliveryService.GetById(id) == null ? false : true;
        }


    }
}
