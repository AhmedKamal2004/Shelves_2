using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelves.API.Requests;
using Shelves.Services.AuthrUseCases;

namespace Shelves.API.Controllers;

//[Authorize(Roles = "Owner")]
[Route("api/[controller]")]
[ApiController]
public class AuthorController : BaseApiController
{
    private readonly IAuthrService _authorService;

    public AuthorController(IAuthrService authorService)
    {
        _authorService = authorService;
    }

    // POST: api/Author
    [HttpPost]
    public async Task<IActionResult> AddAuthor([FromBody] AuthorRequest request)
    {
        var result = await _authorService.AddAuthr(
            request.Name,
            request.BirthDate,
            request.Bio);

        return MapResult(result);
    }

    // GET: api/Author/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAuthorById([FromRoute] Guid id)
    {
        var result = await _authorService.GetAuthrById(id);
        return MapResult(result);
    }

    // GET: api/Author?name=...&pageNumber=0&pageSize=12
    [HttpGet]
    public async Task<IActionResult> GetAllAuthors(
        [FromQuery] string? name,
        [FromQuery] PaginatedRequest request)
    {
        var result = await _authorService.GetAll(
            name,
            request.NormalizedPageNumber,
            request.NormalizedPageSize);

        return MapResult(result);
    }

    // PUT: api/Author/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAuthor(
        [FromRoute] Guid id,
        [FromBody] AuthorRequest request)
    {
        var result = await _authorService.UpdateAuthr(
            id,
            request.Name,
            request.BirthDate?,
            request.Bio?);

        return MapResult(result);
    }

    // DELETE: api/Author/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAuthor([FromRoute] Guid id)
    {
        var result = await _authorService.DeleteAuthr(id);
        return MapResult(result);
    }

    // GET: api/Author/{id}/books
    [HttpGet("{id:guid}/books")]
    public async Task<IActionResult> GetBooksByAuthorId(
        [FromRoute] Guid id,
        [FromQuery] PaginatedRequest request)
    {
        var result = await _authorService.GetBooksByAuthrId(
            id,
            request.NormalizedPageNumber,
            request.NormalizedPageSize);

        return MapResult(result);
    }
}
