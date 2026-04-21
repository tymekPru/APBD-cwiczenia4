using System.ComponentModel.DataAnnotations;
namespace APBD_cwiczenia4.Models.DTOs
{
    public class CreateReservationDto
    {
        public int RoomId { get; set; }

        [Required(AllowEmptyStrings = false)]
        public string OrganizerName { get; set; } = string.Empty;

        [Required(AllowEmptyStrings = false)]
        public string Topic { get; set; } = string.Empty;

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public Reservation.StatusEnum Status { get; set; }
    }
}