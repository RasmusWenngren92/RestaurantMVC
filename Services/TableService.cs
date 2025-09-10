using RestaurantMVC.Services.IServices;
using RestaurantMVC.ViewModel.Tables;

namespace RestaurantMVC.Services
{
    public class TableService : ITableService
    {
        private readonly HttpClient _client;
        public TableService(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("TonksuApi");
        }
        public async Task<bool> CreateTableAsync(CreateTableVM model)
        {
            try
            {
                var createData = new
                {
                    tableNumber = model.TableNumber,
                    seatingCapacity = model.SeatingCapacity,
                    isAvailable = model.IsAvailable
                };
                var response = await _client.PostAsJsonAsync("Table", createData);
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public async Task<bool> DeleteTableAsync(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"Table/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public async Task<List<TableVM>> GetAllTablesAsync()
        {
            try
            {
                var response = await _client.GetAsync("Table");
                if (response.IsSuccessStatusCode)
                {
                    var tables = await response.Content.ReadFromJsonAsync<List<TableVM>>();
                    return tables ?? new List<TableVM>();
                }
                return new List<TableVM>();
            }
            catch (Exception)
            {

                return new List<TableVM>();
            }
        }

        public async Task<TableVM?> GetTableAsync(int id)
        {
            try
            {
                var response = await _client.GetAsync($"Table/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var table = await response.Content.ReadFromJsonAsync<TableVM>();
                    return table;
                }
                return null;
            }
            catch (Exception)
            {

                return null;
            }
        }

        public async Task<bool> UpdateTableAsync(int id, EditTableVM model)
        {
            try
            {
                var updateData = new
                {
                    tableNumber = model.TableNumber,
                    seatingCapacity = model.SeatingCapacity,
                    isAvailable = model.IsAvailable
                };
                var response = await _client.PutAsJsonAsync($"Table/{id}", updateData);
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {

                return false;
            }
        }
    }
}
