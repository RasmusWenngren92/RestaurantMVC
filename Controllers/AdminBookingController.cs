using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantMVC.Services.IServices;
using RestaurantMVC.ViewModel.Bookings;

namespace RestaurantMVC.Controllers
{
    [Authorize]
    public class AdminBookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public AdminBookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(DateTime? selectedDate = null, string view = "today")
        {
            var bookings = await _bookingService.GetAllBookingsAsync();

            return View(bookings);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["FormTitle"] = "Create Booking";
            return View(new CreateBookingVM());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingVM model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Invalid data");
                ViewData["FormTitle"] = "Create Booking";
                return View(model);
            }

            var success = await _bookingService.CreateBookingAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "Booking created successfully";
                return RedirectToAction("Index", "AdminBooking");
            }
            ModelState.AddModelError("", "Failed to create booking");
            ViewData["FormTitle"] = "Create Booking";
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _bookingService.GetBookingAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var editModel = new EditBookingVM
            {
                Id = booking.Id,
                StartDateTime = booking.StartDateTime,
                NumberOfGuests = booking.NumberOfGuests,
                TableId = booking.TableNumber
            };

            return View(editModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditBookingVM model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Invalid data");
                ViewData["FormTitle"] = "Edit Booking";
                return View(model);
            }

            var success = await _bookingService.UpdateBookingAsync(model);

            if (success)
            {
                TempData["SuccessMessage"] = "Booking updated successfully";
                return RedirectToAction("Index", "AdminBooking");
            }

            ModelState.AddModelError("", "Failed to update booking");
            ViewData["FormTitle"] = "Edit Booking";
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _bookingService.DeleteBookingAsync(id);

            if (success)
            {
                TempData["SuccessMessage"] = "Booking deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete booking";
            }

            return RedirectToAction("Index", "AdminBooking");
        }
    }
}