using System.ComponentModel.DataAnnotations;

namespace RestaurantMVC.ViewModel.Bookings
{
    public class BookingDetailsVM
    {
        public int PartySize { get; set; }
        public DateTime SelectedDate { get; set; }
        public TimeSpan SelectedTime { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        // Computed properties for display
        public DateTime StartDateTime => SelectedDate.Date.Add(SelectedTime);

        public string FormattedDateTime => StartDateTime.ToString("MMMM dd, yyyy 'at' h:mm tt");
        public string PartySizeText => PartySize == 1 ? "1 guest" : $"{PartySize} guests";
        public string FormattedDate => SelectedDate.ToString("MMMM dd, yyyy");
        public string FormattedTime => DateTime.Today.Add(SelectedTime).ToString("h:mm tt");
        public string? ErrorMessage { get; set; }
    }
}