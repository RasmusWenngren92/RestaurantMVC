using RestaurantMVC.ViewModel.Tables;

namespace RestaurantMVC.Services.IServices
{
    public interface ITableService
    {
        Task<List<TableVM>> GetAllTablesAsync();
        Task<TableVM?> GetTableAsync(int id);
        Task<bool> CreateTableAsync(CreateTableVM model);
        Task<bool> UpdateTableAsync(int id, EditTableVM model);
        Task<bool> DeleteTableAsync(int id);
    }
}
