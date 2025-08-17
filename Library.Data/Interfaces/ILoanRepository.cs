using Library.Domain.Entities;

namespace Library.Data.Interfaces;

public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(Guid id);
    Task<IEnumerable<Loan>> GetAllAsync();
    Task AddAsync(Loan loan);
    Task UpdateAsync(Loan loan);
    Task<IEnumerable<Loan>> GetByBookIdAsync(Guid bookId);
    Task<IEnumerable<Loan>> GetByBorrowerIdAsync(Guid borrowerId);
}