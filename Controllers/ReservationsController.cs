using Microsoft.AspNetCore.Mvc;
using APBD_cwiczenia4.Models;
using APBD_cwiczenia4.Models.DTOs;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace APBD_cwiczenia4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController(Database db) : ControllerBase
    {
        private readonly Database _db = db;

        [HttpGet]
        public ActionResult<List<ReservationDto>> ListReservations([FromQuery] DateOnly? date, [FromQuery] Reservation.StatusEnum? status, [FromQuery] int? roomId)
        {
            IEnumerable<Reservation> reservations = _db.Reservations;

            if (date is not null)
                reservations = reservations.Where(x => x.Date == date.Value);
            if (status is not null)
                reservations = reservations.Where(x => x.Status == status.Value);
            if (roomId is not null)
                reservations = reservations.Where(x => x.RoomId == roomId.Value);

            return MapToDto(reservations).ToList();
        }

        [HttpGet("{id:int}")]
        public ActionResult<ReservationDto> GetReservationById([FromRoute] int id)
        {
            var reservation = _db.Reservations.FirstOrDefault(x => x.Id == id);
            return reservation is not null ? MapToDto(reservation) : NotFound();
        }

        [HttpPost]
        public ActionResult<ReservationDto> AddReservation([FromBody] CreateReservationDto createReservation)
        {
            if (createReservation.StartTime >= createReservation.EndTime)
                return BadRequest("End time must be greater than start time!");

            var room = _db.Rooms.FirstOrDefault(x => x.Id == createReservation.RoomId);
            if (room is null)
                return NotFound("No room with provided Id exists!");
            if (!room.IsActive)
                return BadRequest("The room with provided Id is not active!");

            var otherReservations = _db.Reservations
                .Where(x => x.Date == createReservation.Date && x.RoomId == createReservation.RoomId)
                .Any(x =>
                    (x.StartTime >= createReservation.StartTime && x.StartTime < createReservation.EndTime)
                    ||
                    (x.EndTime >= createReservation.StartTime && x.EndTime <= createReservation.EndTime)
                    ||
                    (x.StartTime <= createReservation.StartTime && x.EndTime >= createReservation.EndTime)
                );
            if (otherReservations)
                return Conflict("There are other reservations colliding with provided start and end times.");

            var reservation = new Reservation
            {
                Id = _db.Reservations.Count != 0 ? _db.Reservations.Max(x => x.Id) + 1 : 1,
                RoomId = createReservation.RoomId,
                OrganizerName = createReservation.OrganizerName,
                Topic = createReservation.Topic,
                Date = createReservation.Date,
                StartTime = createReservation.StartTime,
                EndTime = createReservation.EndTime,
                Status = createReservation.Status
            };

            _db.Reservations.Add(reservation);

            return CreatedAtAction(nameof(GetReservationById), new { reservation.Id }, MapToDto(reservation));
        }

        [HttpPut("{id:int}")]
        public ActionResult<ReservationDto> UpdateReservation([FromRoute] int id, [FromBody] CreateReservationDto updateReservation)
        {
            var reservation = _db.Reservations.FirstOrDefault(x => x.Id == id);

            if (reservation is null)
                return NotFound();

            if (updateReservation.StartTime >= updateReservation.EndTime)
                return BadRequest("End time must be greater than start time!");

            var room = _db.Rooms.FirstOrDefault(x => x.Id == updateReservation.RoomId);
            if (room is null)
                return BadRequest("No room with provided Id exists!");
            if (!room.IsActive)
                return BadRequest("The room with provided Id is not active!");

            var otherReservations = _db.Reservations
                .Where(x => x.Id != id && x.Date == updateReservation.Date && x.RoomId == updateReservation.RoomId)
                .Any(x =>
                    (x.StartTime >= updateReservation.StartTime && x.StartTime <= updateReservation.EndTime)
                    ||
                    (x.EndTime >= updateReservation.StartTime && x.EndTime <= updateReservation.EndTime)
                    ||
                    (x.StartTime <= updateReservation.StartTime && x.EndTime >= updateReservation.EndTime)
                );
            if (otherReservations)
                return Conflict("There are other reservations colliding with provided start and end times.");


            reservation.RoomId = updateReservation.RoomId;
            reservation.OrganizerName = updateReservation.OrganizerName;
            reservation.Topic = updateReservation.Topic;
            reservation.Date = updateReservation.Date;
            reservation.StartTime = updateReservation.StartTime;
            reservation.EndTime = updateReservation.EndTime;
            reservation.Status = updateReservation.Status;

            return MapToDto(reservation);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteReservation([FromRoute] int id)
        {
            var reservation = _db.Reservations.FirstOrDefault(x => x.Id == id);
            if (reservation is null)
                return NotFound();

            _db.Reservations.Remove(reservation);
            return NoContent();
        }


        private IEnumerable<ReservationDto> MapToDto(IEnumerable<Reservation> reservations)
        {
            return reservations.Select(MapToDto);
        }
        private ReservationDto MapToDto(Reservation reservation)
        {
            return new ReservationDto
            {
                Id = reservation.Id,
                RoomId = reservation.RoomId,
                OrganizerName = reservation.OrganizerName,
                Topic = reservation.Topic,
                Date = reservation.Date,
                StartTime = reservation.StartTime,
                EndTime = reservation.EndTime,
                Status = reservation.Status
            };
        }
    }
}