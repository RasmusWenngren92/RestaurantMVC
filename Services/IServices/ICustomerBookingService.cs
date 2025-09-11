using RestaurantMVC.ViewModel.Bookings;

namespace RestaurantMVC.Services.IServices
{
    public interface ICustomerBookingService
    {
        Task<bool> CreateBookingAsync(CustomerBookingVM model);
    }
}