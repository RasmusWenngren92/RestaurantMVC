namespace RestaurantMVC.ViewModel.Bookings
{
    public class EditBookingVM
    {
        public int Id { get; set; }
        public DateTime StartDateTime { get; set; }
        public int NumberOfGuests { get; set; }
        public int TableId { get; set; }
    }
}
