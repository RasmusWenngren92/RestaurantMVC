namespace RestaurantMVC.ViewModel.Bookings
{
    public class BookingVM
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public int NumberOfGuests { get; set; }
        public int TableNumber { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public BookingStatus Status { get; set; }

        public string StatusText => Status.ToString();
        public string FormattedDateTime => StartDateTime.ToString("yyyy-MM-dd HH:mm");
        public string FormattedStartTime => StartDateTime.ToString("HH:mm");
        public string FormattedDate => StartDateTime.ToString("MMM dd");
        public string FormattedDuration => $"{StartDateTime:HH:mm} - {EndDateTime:HH:mm}";

        // Status indicators for dashboard logic
        public bool IsUpcoming => StartDateTime > DateTime.Now;

        public bool IsCurrent => StartDateTime <= DateTime.Now && EndDateTime >= DateTime.Now;
        public bool IsCompleted => EndDateTime < DateTime.Now;

        // Guest display helpers
        public string GuestCountText => NumberOfGuests == 1 ? "1 guest" : $"{NumberOfGuests} guests";

        // Contact availability checks
        public bool HasEmail => !string.IsNullOrEmpty(CustomerEmail);

        public bool HasPhone => !string.IsNullOrEmpty(CustomerPhone);
    }
}