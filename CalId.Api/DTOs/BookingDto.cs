namespace CalId.Api.DTOs
{
    public class BookingDto
    {
        public DateTime StartTime { get; set; }

        public string VisitorEmail { get; set; }

        public string Notes { get; set; }

        public int MeetingTypeId { get; set; }
    }
}
