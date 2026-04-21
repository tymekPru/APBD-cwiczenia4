namespace APBD_cwiczenia4.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public string OrganizerName { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public StatusEnum Status { get; set; }

        public enum StatusEnum
        {
            Planned,
            Confirmed,
            Cancelled
        }

    }
}

