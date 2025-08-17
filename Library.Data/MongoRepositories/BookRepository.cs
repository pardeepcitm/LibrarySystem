using Library.Data.Interfaces;
using Library.Domain.Entities;
using MongoDB.Driver;

namespace Library.Data.MongoRepositories;

public class BookRepository : IBookRepository
{
    private readonly IMongoCollection<Book> _collection;

    public BookRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Book>("Books");
    }

    public async Task<Book?> GetByIdAsync(Guid id) =>
        await _collection.Find(b => b.Id == id).FirstOrDefaultAsync();

    public async Task<IEnumerable<Book>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task AddAsync(Book book) =>
        await _collection.InsertOneAsync(book);

    public async Task UpdateAsync(Book book) =>
        await _collection.ReplaceOneAsync(b => b.Id == book.Id, book);

    public async Task DeleteAsync(Guid id) =>
        await _collection.DeleteOneAsync(b => b.Id == id);
}