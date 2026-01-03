using System.Collections.Generic;
using System.Threading.Tasks;

public interface ILibraryService
{
    Task<List<Book>> GetBooksByAuthorAsync(string author);
    Task<List<Book>> GetAvailableBooksAsync();
    Task<List<string>> GetBookTitlesAsync();
    Task<bool> CheckoutBookAsync(int id);
}