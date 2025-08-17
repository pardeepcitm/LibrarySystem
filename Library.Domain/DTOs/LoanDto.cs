namespace Library.Domain.DTOs;

public record LoanDto(
    Guid Id,
    Guid BookId,
    Guid BorrowerId,
    DateTime BorrowedAt,
    DateTime? ReturnedAt,
    string Status
);