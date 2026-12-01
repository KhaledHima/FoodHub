using FoodHub.Models;
using FoodHub.ViewModels;

namespace FoodHub.Mappers
{
    public static class RestaurantMappers
    {
        public static RestaurantFormViewModel ToFormViewModel(this Restaurant restaurant)
        {
            return new RestaurantFormViewModel
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                Slug = restaurant.Slug,
                Description = restaurant.Description,
                Address = restaurant.Address,
                Phone = restaurant.Phone,
                DeliveryFee = restaurant.DeliveryFee,
                MinOrder = restaurant.MinOrder,
                DeliveryMinutes = restaurant.DeliveryMinutes,
                IsOpen = restaurant.IsOpen,
                CategoryId = restaurant.CategoryId
            };
        }

        public static void ApplyTo(this RestaurantFormViewModel viewModel, Restaurant restaurant)
        {
            restaurant.Name = viewModel.Name;
            restaurant.Slug = viewModel.Slug;
            restaurant.Description = viewModel.Description;
            restaurant.Address = viewModel.Address;
            restaurant.Phone = viewModel.Phone;
            restaurant.DeliveryFee = viewModel.DeliveryFee;
            restaurant.MinOrder = viewModel.MinOrder;
            restaurant.DeliveryMinutes = viewModel.DeliveryMinutes;
            restaurant.IsOpen = viewModel.IsOpen;
            restaurant.CategoryId = viewModel.CategoryId;
        }
    }
}
