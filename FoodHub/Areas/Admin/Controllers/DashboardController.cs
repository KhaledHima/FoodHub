using FoodHub.Areas.Admin.Data;
using FoodHub.Data;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;

        public DashboardController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new AdminDashboardViewModel
            {
                Restaurants = await _db.Restaurants.CountAsync(),
                OpenNow = await _db.Restaurants.CountAsync(restaurant => restaurant.IsOpen),
                MenuItems = await _db.MenuItems.CountAsync(),
                Reviews = await _db.Reviews.CountAsync(),
                RevenueToday = FakeDashboardData.RevenueToday,
                OrdersToday = FakeDashboardData.OrdersToday,
                Week = FakeDashboardData.Week(),
                RecentOrders = FakeDashboardData.RecentOrders()
            };

            return View(viewModel);
        }
    }
}
