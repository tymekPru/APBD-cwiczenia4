# APBD-cwiczenia4

Prosta aplikacja ASP.NET Core Web API do zarzadzania salami i rezerwacjami.
Dane sa przechowywane w pamieci aplikacji (bez bazy danych i EF Core).

## Funkcjonalnosci

- CRUD dla sal (`rooms`)
- CRUD dla rezerwacji (`reservations`)
- Filtrowanie sal po parametrach query (`minCapacity`, `hasProjector`, `activeOnly`)
- Filtrowanie rezerwacji po parametrach query (`date`, `status`, `roomId`)
- Pobieranie sal po kodzie budynku z route (`buildingCode`)
- Walidacja danych wejsciowych i zwracanie odpowiednich statusow HTTP
- Proste reguly biznesowe dla kolizji rezerwacji i aktywnosci sal

## Technologie

- .NET 10
- ASP.NET Core Web API (Controllers)
- In-memory data store (`Database` jako singleton)

## Uruchomienie

1. Przejdz do katalogu projektu.
2. Uruchom:

```bash
dotnet run
```

Domyslnie API bedzie dostepne pod adresem z konsoli (np. `http://localhost:5xxx`).

## Endpoints

### Rooms

- `GET /api/rooms`
- `GET /api/rooms/{id}`
- `GET /api/rooms/building/{buildingCode}`
- `GET /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true`
- `POST /api/rooms`
- `PUT /api/rooms/{id}`
- `DELETE /api/rooms/{id}`

### Reservations

- `GET /api/reservations`
- `GET /api/reservations/{id}`
- `GET /api/reservations?date=2026-05-10&status=confirmed&roomId=2`
- `POST /api/reservations`
- `PUT /api/reservations/{id}`
- `DELETE /api/reservations/{id}`

## Statusy HTTP (glowne)

- `200 OK` - poprawny odczyt lub aktualizacja
- `201 Created` - poprawnie utworzony zasob
- `204 No Content` - poprawne usuniecie
- `404 Not Found` - brak zasobu
- `409 Conflict` - konflikt rezerwacji / blokada usuniecia sali

## Uwagi

- Dane startowe sa inicjalizowane przy starcie aplikacji w pliku `Database.cs`.
