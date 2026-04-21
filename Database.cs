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
                },
                new Room
                {
                    Id = 4,
                    Name = "Delta",
                    BuildingCode = "A",
                    Floor = 2,
                    Capacity = 18,
                    HasProjector = true,
                    IsActive = true
                },
                new Room
                {
                    Id = 5,
                    Name = "Echo",
                    BuildingCode = "B",
                    Floor = 1,
                    Capacity = 10,
                    HasProjector = false,
                    IsActive = true
                },
                new Room
                {
                    Id = 6,
                    Name = "Fokus",
                    BuildingCode = "C",
                    Floor = 4,
                    Capacity = 30,
                    HasProjector = true,
                    IsActive = true
                },
                new Room
                {
                    Id = 7,
                    Name = "Gamma",
                    BuildingCode = "D",
                    Floor = 2,
                    Capacity = 22,
                    HasProjector = false,
                    IsActive = true
                },
                new Room
                {
                    Id = 8,
                    Name = "Helios",
                    BuildingCode = "D",
                    Floor = 5,
                    Capacity = 50,
                    HasProjector = true,
                    IsActive = true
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
                    Date = new DateOnly(2026, 4, 21),
                    StartTime = new TimeOnly(9, 0, 0),
                    EndTime = new TimeOnly(10, 0, 0),
                    Status = Reservation.StatusEnum.Planned
                },
                new Reservation
                {
                    Id = 2,
                    RoomId = 2,
                    OrganizerName = "Anna Nowak",
                    Topic = "Prezentacja wyników",
                    Date = new DateOnly(2026, 4, 21),
                    StartTime = new TimeOnly(11, 0, 0),
                    EndTime = new TimeOnly(12, 30, 0),
                    Status = Reservation.StatusEnum.Confirmed
                },
                new Reservation
                {
                    Id = 3,
                    RoomId = 3,
                    OrganizerName = "Piotr Zieliński",
                    Topic = "Warsztaty zespołu",
                    Date = new DateOnly(2026, 4, 22),
                    StartTime = new TimeOnly(14, 0, 0),
                    EndTime = new TimeOnly(16, 0, 0),
                    Status = Reservation.StatusEnum.Cancelled
                },
                new Reservation
                {
                    Id = 4,
                    RoomId = 4,
                    OrganizerName = "Marta Wiśniewska",
                    Topic = "Daily zespołu backend",
                    Date = new DateOnly(2026, 4, 23),
                    StartTime = new TimeOnly(9, 30, 0),
                    EndTime = new TimeOnly(10, 0, 0),
                    Status = Reservation.StatusEnum.Confirmed
                },
                new Reservation
                {
                    Id = 5,
                    RoomId = 5,
                    OrganizerName = "Paweł Lewandowski",
                    Topic = "Rozmowa rekrutacyjna",
                    Date = new DateOnly(2026, 4, 23),
                    StartTime = new TimeOnly(12, 0, 0),
                    EndTime = new TimeOnly(13, 0, 0),
                    Status = Reservation.StatusEnum.Planned
                },
                new Reservation
                {
                    Id = 6,
                    RoomId = 6,
                    OrganizerName = "Agnieszka Dąbrowska",
                    Topic = "Szkolenie z bezpieczeństwa",
                    Date = new DateOnly(2026, 4, 24),
                    StartTime = new TimeOnly(10, 0, 0),
                    EndTime = new TimeOnly(12, 0, 0),
                    Status = Reservation.StatusEnum.Confirmed
                },
                new Reservation
                {
                    Id = 7,
                    RoomId = 7,
                    OrganizerName = "Kamil Wójcik",
                    Topic = "Planowanie sprintu",
                    Date = new DateOnly(2026, 4, 24),
                    StartTime = new TimeOnly(13, 0, 0),
                    EndTime = new TimeOnly(14, 30, 0),
                    Status = Reservation.StatusEnum.Planned
                },
                new Reservation
                {
                    Id = 8,
                    RoomId = 8,
                    OrganizerName = "Zofia Maj",
                    Topic = "Demo dla klienta",
                    Date = new DateOnly(2026, 4, 25),
                    StartTime = new TimeOnly(15, 0, 0),
                    EndTime = new TimeOnly(16, 0, 0),
                    Status = Reservation.StatusEnum.Confirmed
                },
                new Reservation
                {
                    Id = 9,
                    RoomId = 1,
                    OrganizerName = "Tomasz Kaczmarek",
                    Topic = "Spotkanie 1:1",
                    Date = new DateOnly(2026, 4, 25),
                    StartTime = new TimeOnly(8, 30, 0),
                    EndTime = new TimeOnly(9, 0, 0),
                    Status = Reservation.StatusEnum.Cancelled
                },
                new Reservation
                {
                    Id = 10,
                    RoomId = 4,
                    OrganizerName = "Natalia Król",
                    Topic = "Przegląd architektury",
                    Date = new DateOnly(2026, 4, 26),
                    StartTime = new TimeOnly(11, 0, 0),
                    EndTime = new TimeOnly(12, 0, 0),
                    Status = Reservation.StatusEnum.Planned
                }
            ];
        }
    }
}