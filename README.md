# Todo API

REST API do zarzadzania zadaniami w C#.

## Uruchomienie

```bash
dotnet run
```

API bedzie dostepne na: `http://localhost:5000`
Swagger UI: `http://localhost:5000/swagger`

## Endpointy

### GET /api/tasks
Pobierz wszystkie zadania

### GET /api/tasks/{id}
Pobierz zadanie po ID

### POST /api/tasks
Utworz nowe zadanie
```json
{
  "title": "Nowe zadanie",
  "description": "Opis",
  "priority": 2
}
```

### PUT /api/tasks/{id}
Zaktualizuj zadanie

### PUT /api/tasks/{id}/complete
Oznacz jako wykonane

### DELETE /api/tasks/{id}
Usun zadanie
