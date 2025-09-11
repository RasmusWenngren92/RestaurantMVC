using System.ComponentModel.DataAnnotations;

namespace RestaurantMVC.ViewModel.Bookings
{
    public class TimeSelectionVM
    {
        public int PartySize { get; set; }
        public DateTime SelectedDate { get; set; }

        [Required(ErrorMessage = "Please select a time")]
        [Display(Name = "Select Time")]
        public TimeSpan? SelectedTime { get; set; }

        public List<TimeSpan> AvailableTimeSlots { get; set; } = new List<TimeSpan>();

        public string FormattedDate => SelectedDate.ToString("MMMM dd, yyyy");
        public string PartySizeText => PartySize == 1 ? "1 guest" : $"{PartySize} guests";
        public bool HasAvailableSlots => AvailableTimeSlots.Any();
        public string? ErrorMessage { get; set; }
    }
}