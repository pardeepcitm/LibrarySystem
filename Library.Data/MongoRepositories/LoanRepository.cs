using Library.Data.Interfaces;
using Library.Domain.Entities;
using MongoDB.Driver;

namespace Library.Data.MongoRepositories;

public class LoanRepository : ILoanRepository
{
    private readonly IMongoCollection<Loan> _collection;

    public LoanRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Loan>("Loans");
    }

    public async Task<Loan?> GetByIdAsync(Guid id) =>
        await _collection.Find(l => l.Id == id).FirstOrDefaultAsync();

    public async Task<IEnumerable<Loan>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task AddAsync(Loan loan) =>
        await _collection.InsertOneAsync(loan);

    public async Task UpdateAsync(Loan loan) =>
        await _collection.ReplaceOneAsync(l => l.Id == loan.Id, loan);

    public async Task<IEnumerable<Loan>> GetByBookIdAsync(Guid bookId) =>
        await _collection.Find(l => l.BookId == bookId).ToListAsync();

    public async Task<IEnumerable<Loan>> GetByBorrowerIdAsync(Guid borrowerId) =>
        await _collection.Find(l => l.BorrowerId == borrowerId).ToListAsync();
}