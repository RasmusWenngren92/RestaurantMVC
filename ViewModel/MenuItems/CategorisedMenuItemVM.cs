namespace RestaurantMVC.ViewModel.MenuItems
{
    public class CategorisedMenuItemVM
    {
        public Dictionary<string, List<MenuItemVM>> MenuByCategory { get; set; }
        public List<string> CategoryOrder { get; set; } = new() { "Starter", "Main Course", "Beverages", "Desserts" };
    }
}