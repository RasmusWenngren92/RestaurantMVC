using System.Text.Json;
using RestaurantMVC.Services.IServices;
using RestaurantMVC.ViewModel.Bookings;

namespace RestaurantMVC.Services
{
    public class CustomerBookingService : ICustomerBookingService
    {
        private readonly HttpClient _client;

        public CustomerBookingService(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("TonksuApi");
        }

        public async Task<bool> CreateBookingAsync(CustomerBookingVM model)
        {
            try
            {
                // Step 1: Search for existing customer by email
                var searchResponse = await _client.GetAsync($"Customer/search?email={Uri.EscapeDataString(model.Email)}");

                int customerId;

                if (searchResponse.IsSuccessStatusCode)
                {
                    // Customer exists - get their ID
                    var existingCustomerJson = await searchResponse.Content.ReadAsStringAsync();
                    var existingCustomer = JsonSerializer.Deserialize<CustomerResponse>(existingCustomerJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    customerId = existingCustomer.Id;
                }
                else if (searchResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    // Customer doesn't exist - create new one
                    var customerData = new
                    {
                        firstName = model.Name.Split(' ').FirstOrDefault() ?? model.Name,
                        lastName = model.Name.Split(' ').Skip(1).FirstOrDefault() ?? "",
                        email = model.Email,
                        phoneNumber = model.Phone
                    };

                    var customerResponse = await _client.PostAsJsonAsync("Customer", customerData);
                    if (!customerResponse.IsSuccessStatusCode)
                    {
                        return false;
                    }

                    var customerResponseJson = await customerResponse.Content.ReadAsStringAsync();
                    var newCustomer = JsonSerializer.Deserialize<CustomerResponse>(customerResponseJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    customerId = newCustomer.Id;
                }
                else
                {
                    // Other error occurred in search
                    return false;
                }

                // Step 2: Create booking with the customer ID
                var bookingData = new
                {
                    customerId = customerId,
                    startDateTime = model.StartDateTime,
                    numberOfGuests = model.NumberOfGuests
                };

                var bookingResponse = await _client.PostAsJsonAsync("Booking", bookingData);
                return bookingResponse.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                // Consider logging the exception details for debugging
                return false;
            }
        }
    }

    // Add this class to handle the customer response
    public class CustomerResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}