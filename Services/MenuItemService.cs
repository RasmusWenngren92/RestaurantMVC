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
        public async Task<bool> CreateMenuItemAsync(CreateMenuItemVM model)
        {
            try
            {
                var createData = new
                {
                    name = model.Name,
                    description = model.Description,
                    price = model.Price,
                    category = model.Category,
                    isPopular = model.IsPopular,
                    imageUrl = model.ImageUrl
                };
                var response = await _client.PostAsJsonAsync("MenuItem", createData);
                return response.IsSuccessStatusCode;

            }
            catch (Exception)
            {

                return false;
            }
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
                    var menuItems = await response.Content.ReadFromJsonAsync<List<MenuItemVM>>();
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

        public async Task<List<CategorisedMenuItemVM>> GetMenuItemsByCategoryAsync()
        {
            try
            {
                var menuItems = await GetAllMenuItemsAsync();

                var categorizedMenu = new CategorisedMenuItemVM
                {
                    MenuByCategory = menuItems
                .GroupBy(item => (item.Category))
                .ToDictionary(g => g.Key, g => g.ToList())
                };
                return new List<CategorisedMenuItemVM> { categorizedMenu };
            }
            catch (Exception)
            {

                return new List<CategorisedMenuItemVM>();
            }
        }

        public async Task<bool> UpdateMenuItemAsync(int id, EditMenuItemVM model)
        {
            try
            {
                var updateData = new
                {
                    name = model.Name,
                    description = model.Description,
                    price = model.Price,
                    category = model.Category,
                    isPopular = model.IsPopular,
                    imageUrl = model.ImageUrl
                };
                var response = await _client.PutAsJsonAsync($"MenuItem/{id}", updateData);
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {

                return false;
            }
        }
    }
}
