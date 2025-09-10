using RestaurantMVC.ViewModel.MenuItems;

namespace RestaurantMVC.Services.IServices
{
    public interface IMenuItemService
    {
        Task<List<MenuItemVM>> GetAllMenuItemsAsync();
        Task<MenuItemVM?> GetMenuItemAsync(int id);
        Task<bool> CreateMenuItemAsync(CreateMenuItemVM model);
        Task<bool> UpdateMenuItemAsync(int id, EditMenuItemVM model);
        Task<bool> DeleteMenuItemAsync(int id);
        Task<List<CategorisedMenuItemVM>> GetMenuItemsByCategoryAsync();
    }
}
