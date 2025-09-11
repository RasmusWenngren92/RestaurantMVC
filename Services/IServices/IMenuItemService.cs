using RestaurantMVC.ViewModel.MenuItems;

namespace RestaurantMVC.Services.IServices
{
    public interface IMenuItemService
    {
        Task<List<MenuItemVM>> GetAllMenuItemsAsync();

        Task<MenuItemVM?> GetMenuItemAsync(int id);

        Task<bool> CreateMenuItemAsync(MenuItemVM model);

        Task<bool> UpdateMenuItemAsync(int id, MenuItemVM model);

        Task<bool> DeleteMenuItemAsync(int id);

        Task<List<CategorisedMenuItemVM>> GetMenuItemsByCategoryAsync();
    }
}