using Library.GrpcService;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowersController : ControllerBase
{
    private readonly LibraryService.LibraryServiceClient _grpcClient;

    public BorrowersController(LibraryService.LibraryServiceClient grpcClient)
    {
        _grpcClient = grpcClient;
    }

    [HttpGet("top")]
    public async Task<IActionResult> GetTopBorrowers(DateTime startDate, DateTime endDate)
    {
        var response = await _grpcClient.GetTopBorrowersAsync(new DateRangeRequest
        {
            StartDate = startDate.ToString("O"),
            EndDate = endDate.ToString("O")
        });
        return Ok(response.Borrowers);
    }

    [HttpGet("{userId}/borrowed")]
    public async Task<IActionResult> GetBorrowedBooks(Guid userId, DateTime startDate, DateTime endDate)
    {
        var response = await _grpcClient.GetBorrowedBooksByUserAsync(new UserBorrowRequest
        {
            UserId = userId.ToString(),
            StartDate = startDate.ToString("O"),
            EndDate = endDate.ToString("O")
        });
        return Ok(response.Books);
    }
}