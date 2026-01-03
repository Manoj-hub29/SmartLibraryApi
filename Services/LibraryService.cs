using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class LibraryService : ILibraryService
{
    private readonly List<Book> _books;

    public LibraryService()
    {
        _books = new List<Book>
        {
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", IsAvailable = true, PublishedDate = new DateTime(1925, 4, 10) },
            new Book { Id = 2, Title = "1984", Author = "George Orwell", IsAvailable = true, PublishedDate = new DateTime(1949, 6, 8) },
            new Book { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee", IsAvailable = true, PublishedDate = new DateTime(1960, 7, 11) },
            new Book { Id = 4, Title = "Moby-Dick", Author = "Herman Melville", IsAvailable = false, PublishedDate = new DateTime(1851, 10, 18) },
            new Book { Id = 5, Title = "The Catcher in the Rye", Author = "J.D. Salinger", IsAvailable = true, PublishedDate = new DateTime(1951, 7, 16) }
        };
    }

    public async Task<List<Book>> GetBooksByAuthorAsync(string author)
    {
        await Task.Delay(500); // Simulating DB delay
        return _books.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public async Task<List<Book>> GetAvailableBooksAsync()
    {
        await Task.Delay(500); // Simulating DB delay
        return _books.Where(b => b.IsAvailable).ToList();
    }

    public async Task<List<string>> GetBookTitlesAsync()
    {
        await Task.Delay(500); // Simulating DB delay
        return _books.Select(b => b.Title).ToList();
    }

   public async Task<bool> CheckoutBookAsync(int id)
{
    await Task.Delay(500); // Simulate DB delay

    var book = _books.FirstOrDefault(b => b.Id == id);
    if (book == null || !book.IsAvailable)
    {
        return false;
    }

    // Create a NEW record with IsAvailable = false
    var updatedBook = book with { IsAvailable = false };

    // Replace old book with updated one
    var index = _books.IndexOf(book);
    _books[index] = updatedBook;

    return true;
}
}