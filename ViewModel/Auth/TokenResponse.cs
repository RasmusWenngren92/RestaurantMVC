namespace RestaurantMVC.ViewModel.Auth
{
    public class TokenResponse
    {
        public string Token { get; set; }
        public string Email { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
