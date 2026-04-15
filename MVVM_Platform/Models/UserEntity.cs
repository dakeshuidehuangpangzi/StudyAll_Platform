namespace Models
{
    public class UserEntity
    {
        public int userId { get; set; }
        public string userName { get; set; }
        public string? passwrod { get; set; }
        public string userIcon { get; set; }
        public string realName { get; set; }
        public int? age { get; set; }
        public int? state { get; set; }
        public int? viewType { get; set; }
        public string? token { get; set; }
    }
}