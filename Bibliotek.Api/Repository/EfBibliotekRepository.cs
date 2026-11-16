using Bibliotek.Api.Data;
using Bibliotek.Core.Repository;

namespace Bibliotek.Api.Repository;
public class EfBibliotekRepository : IBookRepository
{
    private readonly BibliotekDbContext _context;

    public EfBibliotekRepository(BibliotekDbContext context)
    {
        _context = context;
    }

    public async Task AddBook(Book book)
    {
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Book>> GetAll()
    {
        return _context.Books.ToList();
    }

    public async Task<Book.BookStatus> CheckAvailability(Guid bookId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
            throw new Exception("Book not found");
        return book.Status;
    }

    public async Task BorrowBook(Guid bookId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
            throw new Exception("Book not found");
        if (book.Status != Book.BookStatus.Available)
            throw new Exception("Book is not available for borrowing");
        book.Status = Book.BookStatus.Unavailable;
        await _context.SaveChangesAsync();
    }

    public async Task ReturnBook(Guid bookId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
            throw new Exception("Book not found");
        if (book.Status != Book.BookStatus.Unavailable)
            throw new Exception("Book is not borrowed");
        book.Status = Book.BookStatus.Available;
        await _context.SaveChangesAsync();
    }
}