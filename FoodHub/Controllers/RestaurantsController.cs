using FoodHub.Data;
using FoodHub.Mappers;
using FoodHub.Models;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers
{
    public class RestaurantsController : Controller
    {
        private readonly AppDbContext _db;

        public RestaurantsController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? category, string? q)
        {
            var query = _db.Restaurants
                .AsNoTracking()
                .Include(restaurant => restaurant.Category)
                .Include(restaurant => restaurant.Reviews)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(restaurant => restaurant.Category!.Slug == category);
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(restaurant => restaurant.Name.Contains(q) ||
                    (restaurant.Description != null && restaurant.Description.Contains(q)));
            }

            var restaurants = await query
                .OrderByDescending(restaurant => restaurant.IsOpen)
                .ThenBy(restaurant => restaurant.Name)
                .ToListAsync();

            ViewBag.Categories = await _db.Categories
                .AsNoTracking()
                .OrderBy(item => item.Name)
                .ToListAsync();
            ViewData["CurrentCategory"] = category;
            ViewData["Search"] = q;

            return View(restaurants);
        }

        public async Task<IActionResult> Details(int id)
        {
            var restaurant = await _db.Restaurants
                .AsNoTracking()
                .Include(item => item.Category)
                .Include(item => item.MenuItems
                    .Where(menuItem => menuItem.IsAvailable)
                    .OrderByDescending(menuItem => menuItem.IsPopular)
                    .ThenBy(menuItem => menuItem.Name))
                .Include(item => item.Reviews.OrderByDescending(review => review.CreatedAt))
                .FirstOrDefaultAsync(item => item.Id == id);

            return restaurant is null ? NotFound() : View(restaurant);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new RestaurantFormViewModel();
            await FillCategoriesAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RestaurantFormViewModel viewModel)
        {
            await AddSlugErrorAsync(viewModel.Slug);

            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync(viewModel);
                return View(viewModel);
            }

            var restaurant = new Restaurant();
            viewModel.ApplyTo(restaurant);
            _db.Restaurants.Add(restaurant);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Restaurant '{restaurant.Name}' was created.";
            return RedirectToAction(nameof(Details), new { id = restaurant.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var restaurant = await _db.Restaurants.FindAsync(id);
            if (restaurant is null)
            {
                return NotFound();
            }

            var viewModel = restaurant.ToFormViewModel();
            await FillCategoriesAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RestaurantFormViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return BadRequest();
            }

            await AddSlugErrorAsync(viewModel.Slug, id);

            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync(viewModel);
                return View(viewModel);
            }

            var restaurant = await _db.Restaurants.FindAsync(id);
            if (restaurant is null)
            {
                return NotFound();
            }

            viewModel.ApplyTo(restaurant);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Changes saved.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var restaurant = await _db.Restaurants
                .AsNoTracking()
                .Include(item => item.Category)
                .Include(item => item.MenuItems)
                .FirstOrDefaultAsync(item => item.Id == id);

            return restaurant is null ? NotFound() : View(restaurant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var restaurant = await _db.Restaurants.FindAsync(id);
            if (restaurant is null)
            {
                return NotFound();
            }

            _db.Restaurants.Remove(restaurant);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"'{restaurant.Name}' was deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task FillCategoriesAsync(RestaurantFormViewModel viewModel)
        {
            var categories = await _db.Categories
                .AsNoTracking()
                .OrderBy(category => category.Name)
                .ToListAsync();

            viewModel.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name), viewModel.CategoryId);
        }

        private async Task AddSlugErrorAsync(string slug, int? excludedId = null)
        {
            var exists = await _db.Restaurants.AnyAsync(restaurant =>
                restaurant.Slug == slug && (!excludedId.HasValue || restaurant.Id != excludedId.Value));

            if (exists)
            {
                ModelState.AddModelError(nameof(RestaurantFormViewModel.Slug), "This slug is already used by another restaurant.");
            }
        }
    }
}
