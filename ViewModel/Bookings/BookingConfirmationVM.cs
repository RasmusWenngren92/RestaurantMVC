namespace RestaurantMVC.ViewModel.Bookings
{
    public class BookingConfirmationVM
    {
        public string Name { get; set; }
        public DateTime StartDateTime { get; set; }
        public int NumberOfGuests { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}