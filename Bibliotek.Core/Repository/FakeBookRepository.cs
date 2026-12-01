using Microsoft.EntityFrameworkCore.InMemory;
using Bibliotek.Core.Repository;


namespace Bibliotek.Core.Repository;

public class FakeBookRepository : IBookRepository
{
    private readonly List<Book> _bookShelf = new List<Book>();

    public Task AddBook(Book book)
    {
        _bookShelf.Add(book);
        return Task.CompletedTask;
    }
    public Task<IReadOnlyList<Book>> GetAll(Guid userId)
    {
        return Task.FromResult((IReadOnlyList<Book>)_bookShelf);
    }

    public Task<Book.BookStatus> CheckAvailability(Guid bookId, Guid userId) // returns true if the book is available to be borrowed
    {
        Book? book = _bookShelf.FirstOrDefault(x => x.Id == bookId);
        if(book == null)
            throw new ArgumentException("Book not found");
        else if(book.Status == Book.BookStatus.Available)
            return Task.FromResult(Book.BookStatus.Available);
        else
            return Task.FromResult(Book.BookStatus.Unavailable);
    }
    public Task BorrowBook(Guid bookId, Guid userId)
    { 
        Book? book = _bookShelf.FirstOrDefault(x => x.Id == bookId);
        if(book == null)
        {
            throw new Exception("Book not found");
        }
        else if(book.Status == Book.BookStatus.Unavailable)
        {
            throw new Exception("Book is already borrowed");
        }
        else
            book.Status = Book.BookStatus.Unavailable;
        return Task.CompletedTask;
    }
    public Task ReturnBook(Guid bookId, Guid userId)
    {
        Book? book = _bookShelf.FirstOrDefault(x => x.Id == bookId);
        if(book != null)
            book.Status = Book.BookStatus.Available;
        return Task.CompletedTask;
    }
       public Task<Book> UpdateBook(Guid bookId, Book book, Guid userId)
    {
        Book? oldBook = _bookShelf.Find(book => book.Id == bookId);
        if(oldBook == null)
            throw new KeyNotFoundException($"Book with ID {bookId} was not found.");
        oldBook.Name = book.Name;
        return Task.FromResult(oldBook);
    }
    public Task DeleteBook(Guid bookId, Guid userId)
    {   
        Book? book = _bookShelf.Find(book => book.Id == bookId);
        if(book == null)
            throw new KeyNotFoundException($"Book with ID {bookId} was not found.");
        _bookShelf.Remove(book);
        return Task.CompletedTask;
    }
    public Task<Book?> GetBookById(Guid bookId, Guid userId)
    {   
        Book? book = _bookShelf.FirstOrDefault(book => book.Id == bookId);
        return Task.FromResult(book);
    }
    public Task<IReadOnlyList<Book>> SearchBook(string searchTerm, Guid userId)
    {   
        string[] searchWords = searchTerm.Split
            (' ', 
            StringSplitOptions.RemoveEmptyEntries
        );

        IReadOnlyList<Book> result = _bookShelf
            .Where(book => searchWords.All(word =>
                book.Name.Contains(word, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        
        return Task.FromResult(result);
    }
    public  Task<IReadOnlyList<Book>> GetBooksByStatus(Book.BookStatus status, Guid userId)
    {
        return Task.FromResult<IReadOnlyList<Book>>(
            _bookShelf
            .Where(b => b.Status == status)
            .ToList()
            );
    }
    public Task ChangeStatus(Guid bookId, Book.BookStatus status, Guid userId)
    {
        Book? book = _bookShelf.Find(book => book.Id == bookId);

        if (book is null)
            throw new KeyNotFoundException($"Book with ID {bookId} was not found.");

        book.Status = status;

        return Task.CompletedTask;
    }
}