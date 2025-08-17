using Library.Data.Interfaces;
using Library.Domain.Entities;
using MongoDB.Driver;

namespace Library.Data.MongoRepositories;

public class BorrowerRepository : IBorrowerRepository
{
    private readonly IMongoCollection<Borrower> _collection;

    public BorrowerRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Borrower>("Borrowers");
    }

    public async Task<Borrower?> GetByIdAsync(Guid id) =>
        await _collection.Find(b => b.Id == id).FirstOrDefaultAsync();

    public async Task<IEnumerable<Borrower>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task AddAsync(Borrower borrower) =>
        await _collection.InsertOneAsync(borrower);

    public async Task UpdateAsync(Borrower borrower) =>
        await _collection.ReplaceOneAsync(b => b.Id == borrower.Id, borrower);

    public async Task DeleteAsync(Guid id) =>
        await _collection.DeleteOneAsync(b => b.Id == id);
}