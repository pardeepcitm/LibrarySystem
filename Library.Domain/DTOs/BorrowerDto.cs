namespace Library.Domain.DTOs;

public record BorrowerDto(
    Guid Id,
    string FullName,
    string Email
);