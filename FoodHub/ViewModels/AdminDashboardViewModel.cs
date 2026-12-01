namespace FoodHub.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int Restaurants { get; set; }
        public int OpenNow { get; set; }
        public int MenuItems { get; set; }
        public int Reviews { get; set; }
        public decimal RevenueToday { get; set; }
        public int OrdersToday { get; set; }
        public List<DailyOrders> Week { get; set; } = [];
        public List<RecentOrder> RecentOrders { get; set; } = [];
    }

    public record DailyOrders(string Day, int Orders);

    public record RecentOrder(int Id, string Customer, string Restaurant, decimal Total, string Status, DateTime PlacedAt);
}
