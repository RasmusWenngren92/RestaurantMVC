using RestaurantMVC.Services.IServices;
using RestaurantMVC.ViewModel.MenuItems;

namespace RestaurantMVC.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly HttpClient _client;
        public MenuItemService(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("TonksuApi");
        }
        public Task<bool> CreateMenuItemAsync(CreateMenuItemVM model)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteMenuItemAsync(int id)
        {
            try
            {
               var response = await _client.DeleteAsync($"MenuItem/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public async Task<List<MenuItemVM>> GetAllMenuItemsAsync()
        {
            try
            {
                var response = await _client.GetAsync("MenuItem");
                if (response.IsSuccessStatusCode)
                {
                    var menuItems = response.Content.ReadFromJsonAsync<List<MenuItemVM>>().Result;
                    return menuItems ?? new List<MenuItemVM>();
                }
                return new List<MenuItemVM>();
            }
            catch (Exception ex)
            {
                return new List<MenuItemVM>();
            }
        }

        public async Task<MenuItemVM?> GetMenuItemAsync(int id)
        {
            try
            {
                 var response = await _client.GetAsync($"MenuItem/{id}");
                if (response.IsSuccessStatusCode)
                    {
                    var menuItem = await response.Content.ReadFromJsonAsync<MenuItemVM>();
                    return menuItem;
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<List<CategoryMenuItemVM>> GetMenuItemsByCategoryAsync(CategoryMenuItemVM model)
        {
            try
            {
               var response = await _client.GetAsync($"MenuItem/category/{model.CategoryId}");
                if (response.IsSuccessStatusCode)
                {
                    var menuItems = await response.Content.ReadFromJsonAsync<List<CategoryMenuItemVM>>();
                    return menuItems ?? new List<CategoryMenuItemVM>();
                }
                return new List<CategoryMenuItemVM>();

            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<bool> UpdateMenuItemAsync(int id, EditMenuItemVM model)
        {
            try
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
