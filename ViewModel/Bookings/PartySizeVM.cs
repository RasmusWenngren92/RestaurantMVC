using System.ComponentModel.DataAnnotations;

namespace RestaurantMVC.ViewModel.Bookings
{
    public class PartySizeVM
    {
        [Required(ErrorMessage = "Please specify the number of guests")]
        [Range(1, 8, ErrorMessage = "Party size must be between 1 and 8 guests")]
        [Display(Name = "Number of Guests")]
        public int NumberOfGuests { get; set; }

        public string? ErrorMessage { get; set; }
    }
}