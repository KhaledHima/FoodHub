using Microsoft.AspNetCore.Mvc;

namespace FoodHub.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RestaurantsController : Controller
    {
        public IActionResult Index(string? category, string? q) => RedirectToAction("Index", "Restaurants", new { area = "", category, q });

        public IActionResult Details(int id) => RedirectToAction("Details", "Restaurants", new { area = "", id });

        public IActionResult Create() => RedirectToAction("Create", "Restaurants", new { area = "" });

        public IActionResult Edit(int id) => RedirectToAction("Edit", "Restaurants", new { area = "", id });

        public IActionResult Delete(int id) => RedirectToAction("Delete", "Restaurants", new { area = "", id });
    }
}
