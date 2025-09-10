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
        public Task<bool> CreateTableAsync(CreateTableVM model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteTableAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<TableVM>> GetAllTablesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<TableVM?> GetTableAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateTableAsync(int id, EditTableVM model)
        {
            throw new NotImplementedException();
        }
    }
}
