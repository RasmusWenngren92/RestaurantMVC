using System.ComponentModel.DataAnnotations;

namespace RestaurantMVC.ViewModel.Bookings
{
    public class DateSelectionVM
    {
        public int PartySize { get; set; }

        [Required(ErrorMessage = "Please select a date")]
        [Display(Name = "Select Date")]
        public DateTime? SelectedDate { get; set; }

        public List<DateTime> AvailableDates { get; set; } = new List<DateTime>();

        public string? ErrorMessage { get; set; }
        public bool HasAvailableDates => AvailableDates.Any();
        public string PartySizeText => PartySize == 1 ? "1 guest" : $"{PartySize} guests";
    }
}