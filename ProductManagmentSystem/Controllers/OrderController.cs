using Microsoft.AspNetCore.Mvc;
using ProductManagmentSystem.Models.Repositories;

namespace ProductManagmentSystem.Controllers
{
    public class OrderController : Controller
    {
        IOrderRepository _orderRepository;

        public OrderController(IOrderRepository orderRepository)
        {
            this._orderRepository = orderRepository;
        }
        public IActionResult Index()
        {
            List<Order> Orders = _orderRepository.GetOrders();
            return View("OrdersView", Orders);
        }
    }
}
