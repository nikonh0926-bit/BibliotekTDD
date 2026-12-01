using Microsoft.EntityFrameworkCore;
using Bibliotek.Api.Data;
using Bibliotek.Core.Repository;
using Bibliotek.Core.Service;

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

    public async Task<IReadOnlyList<Book>> GetAll(Guid userId)
    {
        return await _context.Books.ToListAsync();
    }

    public async Task<Book.BookStatus> CheckAvailability(Guid bookId, Guid userId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
            throw new Exception("Book not found");
        return book.Status;
    }

    public async Task BorrowBook(Guid bookId, Guid userId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
            throw new Exception("Book not found");
        if (book.Status != Book.BookStatus.Available)
            throw new Exception("Book is not available for borrowing");
        book.Status = Book.BookStatus.Unavailable;
        await _context.SaveChangesAsync();
    }

    public async Task ReturnBook(Guid bookId, Guid userId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
            throw new Exception("Book not found");
        if (book.Status != Book.BookStatus.Unavailable)
            throw new Exception("Book is not borrowed");
        book.Status = Book.BookStatus.Available;
        await _context.SaveChangesAsync();
    }
    public async Task<Book> UpdateBook(Guid bookId, Book book, Guid userId)
    {
        Book? oldBook = await _context.Books.FindAsync(bookId);
        if(oldBook == null)
            throw new KeyNotFoundException($"Book with ID {bookId} was not found.");
        oldBook.Name = book.Name;
        await _context.SaveChangesAsync();
        return oldBook;
    }
    public async Task DeleteBook(Guid bookId, Guid userId)
    {
        Book? book = await _context.Books.FindAsync(bookId);

        if(book == null)
            throw new KeyNotFoundException($"Book with ID:{bookId} was not found.");
        
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
    }
    public Task<Book?> GetBookById(Guid Id, Guid userId)
    {
        return _context.Books.FindAsync(Id).AsTask();
    }
    public async Task<IReadOnlyList<Book>> SearchBook(string searchTerm, Guid userId)
    {
        string[] searchWords = searchTerm.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries
        );

        return await _context.Books
            .Where(book => searchWords.All(word =>
                EF.Functions.ILike(book.Name, $"%{word}%")))
            .ToListAsync();
    }
    public async Task<IReadOnlyList<Book>> GetBooksByStatus(Book.BookStatus status, Guid userId)
    {
        return await _context.Books
            .Where(b => b.Status == status)
            .ToListAsync();
    }
    public async Task ChangeStatus(Guid Id, Book.BookStatus status, Guid userId)
    {
        Book? oldBook = await _context.Books.FindAsync(Id);
        if(oldBook == null)
            throw new KeyNotFoundException($"Book with ID {Id} was not found.");
        oldBook.Status = status;
        await _context.SaveChangesAsync();
    }
}