namespace RestaurantMVC.ViewModel.Tables
{
    public class CreateTableVM
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public int SeatingCapacity { get; set; }
        public bool IsAvailable { get; set; }
    }
}
