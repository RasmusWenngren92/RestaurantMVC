using RestaurantMVC.ViewModel.Bookings;

namespace RestaurantMVC.Services.IServices
{
    public interface IBookingService
    {
        Task<List<BookingVM>> GetAllBookingsAsync();

        Task<BookingVM?> GetBookingAsync(int id);

        Task<bool> CreateBookingAsync(CreateBookingVM model);

        Task<bool> UpdateBookingAsync(EditBookingVM model);

        Task<bool> DeleteBookingAsync(int id);

        Task<int> FindOrCreateCustomerAsync(CreateBookingVM model);
    }
}