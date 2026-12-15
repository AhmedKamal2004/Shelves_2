namespace Shelves.API.Requests;

public class ReservationRequest
{
    public Guid ClientId { get; set; }
    public Guid BookId { get; set; }
    public DateTime EndDate { get; set; }
}
