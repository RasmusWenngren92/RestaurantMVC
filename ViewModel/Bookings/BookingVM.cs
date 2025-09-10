namespace RestaurantMVC.ViewModel.Bookings
{
    public class BookingVM
    {
        public int Id { get; set; } 
        public string CustomerName { get; set; }
        public int NumberOfGuests { get; set; }
        public int TableNumber { get; set; }
        public DateTime StartDateTime { get; set; }
        public BookingStatus Status { get; set; }

        public string StatusText => Status.ToString();
        public string FormattedDateTime => StartDateTime.ToString("yyyy-MM-dd HH:mm");
    }
}
