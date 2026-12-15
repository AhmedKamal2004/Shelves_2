using Microsoft.AspNetCore.Mvc;
using Shelves.API.Requests;
using Shelves.Services.ReservationUseCase;

namespace Shelves.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReservationController : BaseApiController
{
    private readonly IReservationService _reservationService;

    public ReservationController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    // POST: api/Reservation
    [HttpPost]
    public async Task<IActionResult> AddReservation(
        [FromBody] ReservationRequest request)
    {
        var result = await _reservationService.AddReservation(
            request.ClientId,
            request.BookId,
            request.EndDate);

        return MapResult(result);
    }

    // GET: api/Reservation/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetReservationById([FromRoute] Guid id)
    {
        var result = await _reservationService.GetReservationById(id);
        return MapResult(result);
    }

    // GET: api/Reservation?pageNumber=0&pageSize=12
    [HttpGet]
    public async Task<IActionResult> GetAllReservations(
        [FromQuery] PaginatedRequest request)
    {
        var result = await _reservationService.GetAllReservations(
            request.NormalizedPageNumber,
            request.NormalizedPageSize);

        return MapResult(result);
    }

    // GET: api/Reservation/client/{clientId}
    [HttpGet("client/{clientId:guid}")]
    public async Task<IActionResult> GetReservationsByClientId(
        [FromRoute] Guid clientId,
        [FromQuery] PaginatedRequest request)
    {
        var result = await _reservationService.GetReservationsByClientId(
            clientId,
            request.NormalizedPageNumber,
            request.NormalizedPageSize);

        return MapResult(result);
    }

    // GET: api/Reservation/book/{bookId}
    [HttpGet("book/{bookId:guid}")]
    public async Task<IActionResult> GetReservationsByBookId(
        [FromRoute] Guid bookId,
        [FromQuery] PaginatedRequest request)
    {
        var result = await _reservationService.GetAllReservationsByBookId(
            bookId,
            request.NormalizedPageNumber,
            request.NormalizedPageSize);

        return MapResult(result);
    }

    // POST: api/Reservation/{id}/return
    [HttpPost("{id:guid}/return")]
    public async Task<IActionResult> ReturnReservation([FromRoute] Guid id)
    {
        var result = await _reservationService.ReturnReservation(id);

        return result.Match(
            onValue: (value, status) => Success(new
            {
                Reservation = value.Reservation,
                TotalMoney = value.TotalMoney
            }, status),
            onError: errors => ErrorsPassed(errors));
    }
}
