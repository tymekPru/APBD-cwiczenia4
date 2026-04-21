using APBD_cwiczenia4.Models;
namespace APBD_cwiczenia4
{
    public class Database
    {
        public List<Room> Rooms { get; set; }
        public List<Reservation> Reservations { get; set; }

        public Database()
        {
            Rooms =
            [
                new Room
                {
                    Id = 1,
                    Name = "Atlas",
                    BuildingCode = "A",
                    Floor = 1,
                    Capacity = 12,
                    HasProjector = true,
                    IsActive = true
                },
                new Room
                {
                    Id = 2,
                    Name = "Baltic",
                    BuildingCode = "B",
                    Floor = 2,
                    Capacity = 24,
                    HasProjector = false,
                    IsActive = true
                },
                new Room
                {
                    Id = 3,
                    Name = "Cosmos",
                    BuildingCode = "C",
                    Floor = 3,
                    Capacity = 40,
                    HasProjector = true,
                    IsActive = false
                }
            ];

            Reservations =
            [
                new Reservation
                {
                    Id = 1,
                    RoomId = 1,
                    OrganizerName = "Jan Kowalski",
                    Topic = "Spotkanie projektowe",
                    Date = new DateTime(2026, 4, 21),
                    StartTime = new DateTime(2026, 4, 21, 9, 0, 0),
                    EndTime = new DateTime(2026, 4, 21, 10, 0, 0),
                    Status = Reservation.StatusEnum.Planned
                },
                new Reservation
                {
                    Id = 2,
                    RoomId = 2,
                    OrganizerName = "Anna Nowak",
                    Topic = "Prezentacja wyników",
                    Date = new DateTime(2026, 4, 21),
                    StartTime = new DateTime(2026, 4, 21, 11, 0, 0),
                    EndTime = new DateTime(2026, 4, 21, 12, 30, 0),
                    Status = Reservation.StatusEnum.Confirmed
                },
                new Reservation
                {
                    Id = 3,
                    RoomId = 3,
                    OrganizerName = "Piotr Zieliński",
                    Topic = "Warsztaty zespołu",
                    Date = new DateTime(2026, 4, 22),
                    StartTime = new DateTime(2026, 4, 22, 14, 0, 0),
                    EndTime = new DateTime(2026, 4, 22, 16, 0, 0),
                    Status = Reservation.StatusEnum.Cancelled
                }
            ];
        }
    }
}