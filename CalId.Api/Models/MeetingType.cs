namespace CalId.Api.Models
{
    public class MeetingType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        
        public int DurationMinutes { get; set; }

        public int BufferMinutes { get; set; }

        public string Description { get; set; }

        public bool AllowAgenda { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

    }
}
