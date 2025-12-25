namespace CalId.Api.Models
{
    public class CalendarSync
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Provider { get; set; } // Google / Outlook
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }

    }
}
