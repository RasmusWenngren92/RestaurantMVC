using System.Net;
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

                if (searchResponse.StatusCode == HttpStatusCode.OK)
                {
                    // Customer exists - get their ID
                    var existingCustomerJson = await searchResponse.Content.ReadAsStringAsync();
                    var existingCustomer = JsonSerializer.Deserialize<CustomerResponseVM>(existingCustomerJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    customerId = existingCustomer.Id;
                }
                else if (searchResponse.StatusCode == HttpStatusCode.NotFound ||
                 searchResponse.StatusCode == HttpStatusCode.NoContent)
                {
                    // Customer doesn't exist - create new one
                    var nameParts = model.Name.Split(' ', 2);
                    var firstName = nameParts.FirstOrDefault() ?? model.Name;
                    var lastName = nameParts.Length > 1 ? nameParts[1] : "";

                    var customerData = new
                    {
                        firstName = firstName,
                        lastName = lastName,
                        email = model.Email,
                        phoneNumber = model.Phone ?? ""
                    };

                    var customerResponse = await _client.PostAsJsonAsync("Customer", customerData);
                    if (!customerResponse.IsSuccessStatusCode)
                    {
                        var errorContent = await customerResponse.Content.ReadAsStringAsync();
                        // Log the error for debugging
                        Console.WriteLine($"Customer creation failed: {errorContent}");
                        return false;
                    }

                    var customerResponseJson = await customerResponse.Content.ReadAsStringAsync();
                    var newCustomer = JsonSerializer.Deserialize<CustomerResponseVM>(customerResponseJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    customerId = newCustomer.Id;
                }
                else
                {
                    Console.WriteLine($"Customer search failed with status: {searchResponse.StatusCode}");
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
                if (!bookingResponse.IsSuccessStatusCode)
                {
                    var errorContent = await bookingResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"Booking creation failed: {errorContent}");
                }

                return bookingResponse.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CreateBookingAsync: {ex.Message}");
                return false;
            }
        }
    }
}