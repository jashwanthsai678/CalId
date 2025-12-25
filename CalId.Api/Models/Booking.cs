namespace CalId.Api.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string VisitorEmail { get; set; }
        public string Notes { get; set; }
        public string VideoLink { get; set; }

        public int MeetingTypeId { get; set; }
        public MeetingType MeetingType { get; set; }

    }
}
