using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RestaurantMVC.Services.IServices;
using RestaurantMVC.ViewModel.Bookings;

namespace RestaurantMVC.Controllers
{
    public class BookingController : Controller
    {
        private readonly ICustomerBookingService _customerBookingService;
        private readonly HttpClient _client;

        public BookingController(ICustomerBookingService customerBookingService, IHttpClientFactory clientFactory)
        {
            _customerBookingService = customerBookingService;
            _client = clientFactory.CreateClient("TonksuApi");
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("NumberOfGuests");
        }

        // Step 1: Party Size Selection
        [HttpGet]
        public IActionResult NumberOfGuests()
        {
            ClearBookingSession();
            ViewData["Title"] = "Book a Table";
            ViewData["StepTitle"] = "How many guests will be dining?";
            ViewData["StepSubtitle"] = "Step 1 of 4";
            ViewData["CurrentStep"] = 1;
            ViewData["TotalSteps"] = 4;
            return View("NumberOfGuests", new PartySizeVM());
        }

        [HttpPost]
        public IActionResult NumberOfGuests(PartySizeVM model)
        {
            if (!ModelState.IsValid)
            {
                return View("NumberOfGuests", model);
            }

            if (model.NumberOfGuests > 8)
            {
                model.ErrorMessage = "For parties larger than 8 guests, please contact the restaurant directly at (555) 123-4567.";
                return View("NumberOfGuests", model);
            }

            // Store party size in session
            HttpContext.Session.SetInt32("BookingPartySize", model.NumberOfGuests);

            return RedirectToAction("AvailableDates");
        }

        // Step 2: Date Selection
        [HttpGet]
        public async Task<IActionResult> AvailableDates()
        {
            var partySize = HttpContext.Session.GetInt32("BookingPartySize");
            if (!partySize.HasValue)
                return RedirectToAction("NumberOfGuests");
            ViewData["Title"] = "Select Date";
            ViewData["StepTitle"] = "Select a Date";
            ViewData["StepSubtitle"] = $"Step 2 of 4 • Party of {partySize} {(partySize == 1 ? "guest" : "guests")}";
            ViewData["CurrentStep"] = 2;
            ViewData["TotalSteps"] = 4;
            ViewData["BackAction"] = "NumberOfGuests";

            var model = new DateSelectionVM
            {
                PartySize = partySize.Value
            };

            try
            {
                // Call availability API
                var response = await _client.GetAsync($"booking/available-dates?partySize={partySize}&daysAhead=31");

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var availableDateStrings = JsonSerializer.Deserialize<List<string>>(jsonString);
                    model.AvailableDates = availableDateStrings?.Select(d => DateTime.Parse(d)).ToList() ?? new List<DateTime>();
                }
                else
                {
                    model.ErrorMessage = "Unable to load available dates. Please try again.";
                }
            }
            catch (Exception)
            {
                model.ErrorMessage = "An error occurred while loading available dates. Please try again.";
            }

            return View("AvailableDates", model);
        }

        [HttpPost]
        public IActionResult AvailableDates(DateSelectionVM model)
        {
            var partySize = HttpContext.Session.GetInt32("BookingPartySize");
            if (!partySize.HasValue)
                return RedirectToAction("NumberOfGuests");

            model.PartySize = partySize.Value;

            if (!ModelState.IsValid)
            {
                return View("AvailableDates", model);
            }

            // Store selected date in session
            HttpContext.Session.SetString("BookingDate", model.SelectedDate!.Value.ToString("yyyy-MM-dd"));

            return RedirectToAction("AvailableTimes");
        }

        // Step 3: Time Selection
        [HttpGet]
        public async Task<IActionResult> AvailableTimes()
        {
            var partySize = HttpContext.Session.GetInt32("BookingPartySize");
            var dateString = HttpContext.Session.GetString("BookingDate");

            if (!partySize.HasValue || string.IsNullOrEmpty(dateString))
                return RedirectToAction("NumberOfGuests");

            if (!DateTime.TryParse(dateString, out DateTime selectedDate))
                return RedirectToAction("NumberOfGuests");
            ViewData["Title"] = "Select Time";
            ViewData["StepTitle"] = "Select a Time";
            ViewData["StepSubtitle"] = $"Step 3 of 4 • {selectedDate:MMMM dd, yyyy}";
            ViewData["CurrentStep"] = 3;
            ViewData["TotalSteps"] = 4;
            ViewData["BackAction"] = "AvailableDates";

            var model = new TimeSelectionVM
            {
                PartySize = partySize.Value,
                SelectedDate = selectedDate
            };

            try
            {
                // Call time slots API
                var response = await _client.GetAsync($"booking/available-timeslots?date={dateString}&partySize={partySize}");
                Console.WriteLine($"Availability API Status: {response.StatusCode}");
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Availability API Response: {content}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var availableTimeStrings = JsonSerializer.Deserialize<List<string>>(jsonString);
                    model.AvailableTimeSlots = availableTimeStrings?.Select(t => TimeSpan.Parse(t)).ToList() ?? new List<TimeSpan>();
                }
                else
                {
                    model.ErrorMessage = "No time slots available for the selected date. Please choose a different date.";
                }
            }
            catch (Exception)
            {
                model.ErrorMessage = "An error occurred while loading available times. Please try again.";
            }

            return View("AvailableTimes", model);
        }

        [HttpPost]
        public IActionResult AvailableTimes(TimeSelectionVM model)
        {
            var partySize = HttpContext.Session.GetInt32("BookingPartySize");
            var dateString = HttpContext.Session.GetString("BookingDate");

            if (!partySize.HasValue || string.IsNullOrEmpty(dateString))
                return RedirectToAction("NumberOfGuests");

            if (!DateTime.TryParse(dateString, out DateTime selectedDate))
                return RedirectToAction("NumberOfGuests");

            model.PartySize = partySize.Value;
            model.SelectedDate = selectedDate;

            if (!ModelState.IsValid)
            {
                return View("AvailableTimes", model);
            }

            // Store selected time in session
            HttpContext.Session.SetString("BookingTime", model.SelectedTime!.Value.ToString(@"hh\:mm"));

            return RedirectToAction("BookingDetails");
        }

        // Step 4: Personal Details & Confirmation
        [HttpGet]
        public IActionResult BookingDetails()
        {
            var partySize = HttpContext.Session.GetInt32("BookingPartySize");
            var dateString = HttpContext.Session.GetString("BookingDate");
            var timeString = HttpContext.Session.GetString("BookingTime");

            ViewData["Title"] = "Your Details";
            ViewData["StepTitle"] = "Complete Your Reservation";
            ViewData["StepSubtitle"] = "Step 4 of 4 • Almost done!";
            ViewData["CurrentStep"] = 4;
            ViewData["TotalSteps"] = 4;
            ViewData["BackAction"] = "AvailableTimes";

            if (!partySize.HasValue || string.IsNullOrEmpty(dateString) || string.IsNullOrEmpty(timeString))
                return RedirectToAction("NumberOfGuests");

            if (!DateTime.TryParse(dateString, out DateTime selectedDate) ||
                !TimeSpan.TryParse(timeString, out TimeSpan selectedTime))
                return RedirectToAction("NumberOfGuests");

            var model = new BookingDetailsVM
            {
                PartySize = partySize.Value,
                SelectedDate = selectedDate,
                SelectedTime = selectedTime
            };

            return View("BookingDetails", model);
        }

        [HttpPost]
        public async Task<IActionResult> BookingDetails(BookingDetailsVM model)
        {
            var partySize = HttpContext.Session.GetInt32("BookingPartySize");
            var dateString = HttpContext.Session.GetString("BookingDate");
            var timeString = HttpContext.Session.GetString("BookingTime");

            if (!partySize.HasValue || string.IsNullOrEmpty(dateString) || string.IsNullOrEmpty(timeString))
                return RedirectToAction("NumberOfGuests");

            if (!DateTime.TryParse(dateString, out DateTime selectedDate) ||
                !TimeSpan.TryParse(timeString, out TimeSpan selectedTime))
                return RedirectToAction("NumberOfGuests");

            // Restore values from session
            model.PartySize = partySize.Value;
            model.SelectedDate = selectedDate;
            model.SelectedTime = selectedTime;

            if (!ModelState.IsValid)
            {
                return View("BookingDetails", model);
            }

            // Create booking using existing service
            var bookingRequest = new CustomerBookingVM
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                StartDateTime = model.StartDateTime,
                NumberOfGuests = model.PartySize
            };

            try
            {
                var success = await _customerBookingService.CreateBookingAsync(bookingRequest);

                if (success)
                {
                    // Clear session
                    ClearBookingSession();

                    var confirmation = new BookingConfirmationVM
                    {
                        Name = model.Name,
                        StartDateTime = model.StartDateTime,
                        NumberOfGuests = model.PartySize,
                        Email = model.Email,
                        Message = "Your booking has been confirmed! We'll send you an email confirmation shortly."
                    };

                    return View("Confirmation", confirmation);
                }
                else
                {
                    model.ErrorMessage = "Unable to create your booking. The selected time slot may no longer be available. Please try a different time.";
                    return View("BookingDetails", model);
                }
            }
            catch (Exception)
            {
                model.ErrorMessage = "An unexpected error occurred. Please try again or contact us directly.";
                return View("BookingDetails", model);
            }
        }

        public IActionResult BackToStep1() => RedirectToAction("NumberOfGuests");

        public IActionResult BackToStep2() => RedirectToAction("AvailableDates");

        public IActionResult BackToStep3() => RedirectToAction("AvailableTimes");

        // Helper method to clear booking session
        private void ClearBookingSession()
        {
            HttpContext.Session.Remove("BookingPartySize");
            HttpContext.Session.Remove("BookingDate");
            HttpContext.Session.Remove("BookingTime");
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["FormTitle"] = "Book a Table";
            return View(new CustomerBookingVM());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CustomerBookingVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["FormTitle"] = "Book a Table";
                return View(model);
            }

            var success = await _customerBookingService.CreateBookingAsync(model);

            if (success)
            {
                var confirmation = new BookingConfirmationVM
                {
                    Name = model.Name,
                    StartDateTime = model.StartDateTime,
                    NumberOfGuests = model.NumberOfGuests,
                    Email = model.Email,
                    Message = "Your booking has been confirmed! We'll send you an email confirmation shortly."
                };

                return View("Confirmation", confirmation);
            }

            ModelState.AddModelError("", "Unable to create booking. Please try again.");
            ViewData["FormTitle"] = "Book a Table";
            return View(model);
        }
    }
}