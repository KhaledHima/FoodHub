using Microsoft.AspNetCore.Mvc;

namespace FoodHub.Controllers
{
    public class RestaurantController : Controller
    {
        public IActionResult Index(string? category, string? q) => RedirectToAction("Index", "Restaurants", new { category, q });

        public IActionResult Details(int id) => RedirectToAction("Details", "Restaurants", new { id });

        public IActionResult Create() => RedirectToAction("Create", "Restaurants");

        public IActionResult Edit(int id) => RedirectToAction("Edit", "Restaurants", new { id });

        public IActionResult Delete(int id) => RedirectToAction("Delete", "Restaurants", new { id });
    }
}
