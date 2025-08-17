namespace Library.Domain.DTOs;

public record BookDto(
    Guid Id,
    string Title,
    string Author,
    int Pages,
    string Genre,
    int TotalCopies,
    int AvailableCopies
);