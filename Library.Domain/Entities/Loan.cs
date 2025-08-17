using Library.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Library.Domain.Entities;

public class Loan
{
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public Guid BookId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid BorrowerId { get; set; } // Just a foreign key, no BsonId here

    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public LoanStatus Status { get; set; }
}