using Library.Domain.Entities;

namespace Library.Data.Interfaces;

public interface IBorrowerRepository
{
    Task<Borrower?> GetByIdAsync(Guid id);
    Task<IEnumerable<Borrower>> GetAllAsync();
    Task AddAsync(Borrower borrower);
    Task UpdateAsync(Borrower borrower);
    Task DeleteAsync(Guid id);
}