using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly ILibraryService _libraryService;

    public BooksController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    [HttpGet("by-author/{author}")]
    public async Task<ActionResult<List<Book>>> GetBooksByAuthor(string author)
    {
        var books = await _libraryService.GetBooksByAuthorAsync(author);
        if (!books.Any()) return NotFound();
        return Ok(books);
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<Book>>> GetAvailableBooks()
    {
        var books = await _libraryService.GetAvailableBooksAsync();
        return Ok(books);
    }

    [HttpGet("titles")]
    public async Task<ActionResult<List<string>>> GetBookTitles()
    {
        var titles = await _libraryService.GetBookTitlesAsync();
        return Ok(titles);
    }

    [HttpPost("checkout/{id}")]
    public async Task<ActionResult> CheckoutBook(int id)
    {
        var success = await _libraryService.CheckoutBookAsync(id);
        if (!success) return NotFound();
        return Ok();
    }
}