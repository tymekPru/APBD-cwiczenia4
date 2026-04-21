using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using APBD_cwiczenia4.Models;
using APBD_cwiczenia4.Models.DTOs;

namespace APBD_cwiczenia4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController(Database db) : ControllerBase
    {
        private readonly Database _db = db;

        [HttpGet]
        public ActionResult<List<RoomDto>> ListRooms([FromQuery] int? minCapacity = null, [FromQuery] bool? hasProjector = null, [FromQuery] bool? activeOnly = null)
        {
            IEnumerable<Room> rooms = _db.Rooms;

            if (minCapacity is not null)
                rooms = rooms.Where(x => x.Capacity >= minCapacity.Value);
            if (hasProjector is not null)
                rooms = rooms.Where(x => x.HasProjector == hasProjector.Value);
            if (activeOnly is not null)
                rooms = rooms.Where(x => x.IsActive == activeOnly.Value);

            return MapToDto(rooms).ToList();
        }

        [HttpGet("{id:int}")]
        public ActionResult<RoomDto> GetRoomById([FromRoute] int id)
        {
            var room = _db.Rooms.FirstOrDefault(x => x.Id == id);
            return room is not null ? MapToDto(room) : NotFound();
        }

        [HttpGet("building/{buildingCode}")]
        public ActionResult<List<RoomDto>> ListRoomsByBuildingCode([FromRoute] string buildingCode)
        {
            var rooms = _db.Rooms.Where(x => x.BuildingCode == buildingCode);
            return MapToDto(rooms).ToList();
        }

        [HttpPost]
        public ActionResult<RoomDto> AddRoom([FromBody] CreateRoomDto createRoom)
        {
            var room = new Room
            {
                Id = _db.Rooms.Count != 0 ? _db.Rooms.Max(x => x.Id) + 1 : 1,
                Name = createRoom.Name,
                BuildingCode = createRoom.BuildingCode,
                Floor = createRoom.Floor,
                Capacity = createRoom.Capacity,
                HasProjector = createRoom.HasProjector,
                IsActive = createRoom.IsActive
            };

            _db.Rooms.Add(room);

            return CreatedAtAction(nameof(GetRoomById), new { room.Id }, MapToDto(room));
        }

        [HttpPut("{id:int}")]
        public ActionResult<RoomDto> UpdateRoom([FromRoute] int id, [FromBody] CreateRoomDto updateRoom)
        {
            var room = _db.Rooms.FirstOrDefault(x => x.Id == id);
            if (room is null)
                return NotFound();

            room.Name = updateRoom.Name;
            room.BuildingCode = updateRoom.BuildingCode;
            room.Floor = updateRoom.Floor;
            room.Capacity = updateRoom.Capacity;
            room.HasProjector = updateRoom.HasProjector;
            room.IsActive = updateRoom.IsActive;

            return MapToDto(room);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteRoom([FromRoute] int id)
        {
            var room = _db.Rooms.FirstOrDefault(x => x.Id == id);
            if (room is null)
                return NotFound();

            var otherReservations = _db.Reservations
                .Where(x => x.RoomId == id)
                .Any(x =>
                    {
                        var now = DateTime.Now;
                        var reservationEndDatTime = x.Date.ToDateTime(x.EndTime);
                        return reservationEndDatTime > now;
                    }
                );
            if (otherReservations)
                return Conflict("There are other reservations for this room in future. Cannot delete.");

            _db.Rooms.Remove(room);
            return NoContent();
        }


        private IEnumerable<RoomDto> MapToDto(IEnumerable<Room> rooms)
        {
            return rooms.Select(MapToDto);
        }
        private RoomDto MapToDto(Room room)
        {
            return new RoomDto
            {
                Id = room.Id,
                Name = room.Name,
                BuildingCode = room.BuildingCode,
                Floor = room.Floor,
                Capacity = room.Capacity,
                HasProjector = room.HasProjector,
                IsActive = room.IsActive
            };
        }
    }
}