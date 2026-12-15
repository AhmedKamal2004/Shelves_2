namespace Shelves.API.Requests;

public class AuthorRequest
{
    public string Name { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? Bio { get; set; }
}
