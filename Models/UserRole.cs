namespace DS0.Models
{
    public enum UserRole
    {
        Manager,
        Courier,
        Client,
        None
    }

    public class UserSession
    {
        public UserRole Role { get; set; }
        public int? UserId { get; set; }
        public string Login { get; set; }
        public bool IsAuthenticated => Role != UserRole.None;
    }
}