using Grpc.Core;
using Library.Data.Interfaces;
using Library.Domain.Entities;
using MongoDB.Driver;

namespace Library.GrpcService.Services;

public class LibraryGrpcService : LibraryService.LibraryServiceBase
{
    private readonly IBookRepository _bookRepository;
    private readonly IBorrowerRepository _borrowerRepository;
    private readonly ILoanRepository _loanRepository;

    public LibraryGrpcService(
        IBookRepository bookRepository,
        IBorrowerRepository borrowerRepository,
        ILoanRepository loanRepository)
    {
        _bookRepository = bookRepository;
        _borrowerRepository = borrowerRepository;
        _loanRepository = loanRepository;
    }

    public override async Task<BookListResponse> GetMostBorrowedBooks(EmptyRequest request, ServerCallContext context)
    {
        var loans = await _loanRepository.GetAllAsync();
        var grouped = loans.GroupBy(l => l.BookId)
                           .OrderByDescending(g => g.Count())
                           .Take(5)
                           .ToList();

        var books = new List<Book>();
        foreach (var group in grouped)
        {
            var book = await _bookRepository.GetByIdAsync(group.Key);
            if (book != null)
            {
                books.Add(new Book
                {
                    Id = book.Id.ToString(),
                    Title = book.Title,
                    Author = book.Author,
                    Pages = book.Pages
                });
            }
        }

        return new BookListResponse { Books = { books } };
    }

    public override async Task<BookAvailabilityResponse> GetBookAvailability(BookRequest request, ServerCallContext context)
    {
        var book = await _bookRepository.GetByIdAsync(Guid.Parse(request.BookId));
        if (book == null)
            throw new RpcException(new Status(StatusCode.NotFound, "Book not found"));

        return new BookAvailabilityResponse
        {
            AvailableCopies = book.AvailableCopies,
            BorrowedCopies = book.TotalCopies - book.AvailableCopies
        };
    }

    public override async Task<BorrowerListResponse> GetTopBorrowers(DateRangeRequest request, ServerCallContext context)
    {
        var startDate = DateTime.Parse(request.StartDate);
        var endDate = DateTime.Parse(request.EndDate);

        var loans = (await _loanRepository.GetAllAsync())
            .Where(l => l.BorrowedAt >= startDate && l.BorrowedAt <= endDate);

        var topBorrowers = loans.GroupBy(l => l.BorrowerId)
                                .OrderByDescending(g => g.Count())
                                .Take(5);

        var borrowersList = new List<Borrower>();
        foreach (var group in topBorrowers)
        {
            var borrower = await _borrowerRepository.GetByIdAsync(group.Key);
            if (borrower != null)
            {
                borrowersList.Add(new Borrower
                {
                    Id = borrower.Id.ToString(),
                    FullName = borrower.FullName,
                    Email = borrower.Email
                });
            }
        }

        return new BorrowerListResponse { Borrowers = { borrowersList } };
    }

    public override async Task<BookListResponse> GetBorrowedBooksByUser(UserBorrowRequest request, ServerCallContext context)
    {
        var startDate = DateTime.Parse(request.StartDate);
        var endDate = DateTime.Parse(request.EndDate);

        var loans = (await _loanRepository.GetByBorrowerIdAsync(Guid.Parse(request.UserId)))
            .Where(l => l.BorrowedAt >= startDate && l.BorrowedAt <= endDate);

        var books = new List<Book>();
        foreach (var loan in loans)
        {
            var book = await _bookRepository.GetByIdAsync(loan.BookId);
            if (book != null)
            {
                books.Add(new Book
                {
                    Id = book.Id.ToString(),
                    Title = book.Title,
                    Author = book.Author,
                    Pages = book.Pages
                });
            }
        }

        return new BookListResponse { Books = { books } };
    }

    public override async Task<BookListResponse> GetRelatedBooks(BookRequest request, ServerCallContext context)
    {
        var loansWithBook = (await _loanRepository.GetByBookIdAsync(Guid.Parse(request.BookId))).ToList();
        var borrowerIds = loansWithBook.Select(l => l.BorrowerId).Distinct();

        var relatedBookIds = new HashSet<Guid>();
        foreach (var borrowerId in borrowerIds)
        {
            var otherLoans = await _loanRepository.GetByBorrowerIdAsync(borrowerId);
            foreach (var loan in otherLoans)
            {
                if (loan.BookId.ToString() != request.BookId)
                    relatedBookIds.Add(loan.BookId);
            }
        }

        var books = new List<Book>();
        foreach (var bookId in relatedBookIds)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book != null)
            {
                books.Add(new Book
                {
                    Id = book.Id.ToString(),
                    Title = book.Title,
                    Author = book.Author,
                    Pages = book.Pages
                });
            }
        }

        return new BookListResponse { Books = { books } };
    }

    public override async Task<ReadingRateResponse> EstimateReadingRate(ReadingRateRequest request, ServerCallContext context)
    {
        var book = await _bookRepository.GetByIdAsync(Guid.Parse(request.BookId));
        if (book == null)
            throw new RpcException(new Status(StatusCode.NotFound, "Book not found"));

        var borrowDate = DateTime.Parse(request.BorrowDate);
        var returnDate = DateTime.Parse(request.ReturnDate);

        var totalDays = (returnDate - borrowDate).TotalDays;
        if (totalDays <= 0)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid borrow/return dates"));

        var pagesPerDay = book.Pages / totalDays;

        return new ReadingRateResponse { PagesPerDay = pagesPerDay };
    }
}
