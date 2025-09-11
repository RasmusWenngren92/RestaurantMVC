namespace RestaurantMVC.ViewModel.Bookings
{
    public class CustomerBookingVM
    {
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Name { get; set; }

        public DateTime StartDateTime { get; set; } = DateTime.Now.AddHours(1.5);
        public int NumberOfGuests { get; set; }
    }
}