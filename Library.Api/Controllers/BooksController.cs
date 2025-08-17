using Grpc.Core;
using Grpc.Net.Client;
using Library.GrpcService;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly LibraryService.LibraryServiceClient _grpcClient;

    public BooksController(LibraryService.LibraryServiceClient grpcClient)
    {
        _grpcClient = grpcClient;
    }

    [HttpGet("most-borrowed")]
    public async Task<IActionResult> GetMostBorrowedBooks()
    {
        try
        {
            var response = await _grpcClient.GetMostBorrowedBooksAsync(new EmptyRequest());
            return Ok(response.Books);
        }
        catch (RpcException rpcEx)
        {
            Console.WriteLine($"gRPC error: {rpcEx.StatusCode} - {rpcEx.Status.Detail}");
            return StatusCode(StatusCodes.Status502BadGateway, $"Error calling gRPC service: {rpcEx.Status.Detail}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex}");
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }


    [HttpGet("{id}/availability")]
    public async Task<IActionResult> GetAvailability(Guid id)
    {
        var response = await _grpcClient.GetBookAvailabilityAsync(new BookRequest { BookId = id.ToString() });
        return Ok(response);
    }

    [HttpGet("{id}/related")]
    public async Task<IActionResult> GetRelatedBooks(Guid id)
    {
        var response = await _grpcClient.GetRelatedBooksAsync(new BookRequest { BookId = id.ToString() });
        return Ok(response.Books);
    }

    [HttpGet("{id}/reading-rate")]
    public async Task<IActionResult> EstimateReadingRate(Guid id, DateTime borrowDate, DateTime returnDate)
    {
        var response = await _grpcClient.EstimateReadingRateAsync(new ReadingRateRequest
        {
            BookId = id.ToString(),
            BorrowDate = borrowDate.ToString("O"),
            ReturnDate = returnDate.ToString("O")
        });

        return Ok(response);
    }
}