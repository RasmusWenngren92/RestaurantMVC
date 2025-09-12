using RestaurantMVC.Services.IServices;
using RestaurantMVC.ViewModel.Bookings;

namespace RestaurantMVC.Services
{
    public class BookingService : IBookingService
    {
        private readonly HttpClient _client;

        public BookingService(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("TonksuApi");
        }

        public async Task<List<BookingVM>> GetAllBookingsAsync()
        {
            try
            {
                var response = await _client.GetAsync("Booking");
                if (response.IsSuccessStatusCode)
                {
                    var bookings = await response.Content.ReadFromJsonAsync<List<BookingVM>>();
                    return bookings ?? new List<BookingVM>();
                }
                return new List<BookingVM>();
            }
            catch (Exception ex)
            {
                return new List<BookingVM>();
            }
        }

        public async Task<BookingVM?> GetBookingAsync(int id)
        {
            try
            {
                var response = await _client.GetAsync($"Booking/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var booking = await response.Content.ReadFromJsonAsync<BookingVM>();
                    return booking;
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> CreateBookingAsync(CreateBookingVM model)
        {
            try
            {
                int customerId = await FindOrCreateCustomerAsync(model);

                var bookingData = new
                {
                    customerId = customerId,
                    startDateTime = model.StartDateTime,
                    numberOfGuests = model.NumberOfGuests
                };

                var response = await _client.PostAsJsonAsync("Booking", bookingData);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> UpdateBookingAsync(EditBookingVM model)
        {
            try
            {
                var updateData = new
                {
                    startDateTime = model.StartDateTime,
                    numberOfGuests = model.NumberOfGuests,
                    tableId = model.TableId
                };

                var response = await _client.PutAsJsonAsync($"Booking/{model.Id}", updateData);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"Booking/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> FindOrCreateCustomerAsync(CreateBookingVM model)
        {
            try
            {
                var searchResponse = await _client.GetAsync($"Customer/search?email={model.CustomerEmail}");
                if (searchResponse.IsSuccessStatusCode)
                {
                    var existingCustomer = await searchResponse.Content.ReadFromJsonAsync<CustomerResponseVM>();
                    return existingCustomer.Id;
                }
                var customerData = new
                {
                    firstName = model.CustomerFirstName,
                    lastName = model.CustomerLastName,
                    email = model.CustomerEmail,
                    phone = model.CustomerPhone
                };
                var createCustomerResponse = await _client.PostAsJsonAsync("Customer", customerData);
                if (!createCustomerResponse.IsSuccessStatusCode)
                {
                    throw new Exception("Failed to create customer");
                }
                var newCustomer = await createCustomerResponse.Content.ReadFromJsonAsync<CustomerResponseVM>();
                return newCustomer.Id;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}