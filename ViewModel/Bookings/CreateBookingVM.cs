namespace RestaurantMVC.ViewModel.Bookings
{
    public class CreateBookingVM
    {
        public string CustomerFirstName { get; set; }
        public string CustomerLastName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }

        // Booking details
        public DateTime StartDateTime { get; set; }
        public int NumberOfGuests { get; set; }
        public int TableId { get; set; }
    }
}
