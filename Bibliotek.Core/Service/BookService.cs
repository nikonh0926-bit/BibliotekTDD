using Bibliotek.Core.Repository;

namespace Bibliotek.Core.Service;

public class BookService(IBookRepository repository)
{

    public async Task AddBook(string Name)
    {
        
       await repository.AddBook(new Book(Name));
    }
    public async Task<IReadOnlyList<Book>> GetAll()
    {
        List<Book> books = new (await repository.GetAll());
        return books;
    }

    public async Task<Book.BookStatus> CheckAvailability(Guid bookId) // returns the status of the book
    {
        return await repository.CheckAvailability(bookId);
    }
    public async Task BorrowBook(Guid bookId)
    {
        if(await repository.GetBookById(bookId) == null)
            throw new KeyNotFoundException();
        else if(await repository.CheckAvailability(bookId) == Book.BookStatus.Unavailable)
            throw new Exception($"Book with Id:{bookId} not available");
        await repository.BorrowBook(bookId);
    }
    public async Task ReturnBook(Guid bookId)
    {
        if(await repository.GetBookById(bookId) == null)
            throw new KeyNotFoundException();
        else if(await repository.CheckAvailability(bookId) == Book.BookStatus.Available)
            throw new Exception($"Book with Id:{bookId} is already available");
        await repository.ReturnBook(bookId);
    }
        public async Task<Book> UpdateBook(Guid bookId, Book book)
    {
        if(await repository.GetBookById(bookId) == null)
            throw new KeyNotFoundException();
        return await repository.UpdateBook(bookId, book);
    }
    public async Task DeleteBook(Guid bookId)
    {   
        if(await repository.GetBookById(bookId) == null)
            throw new KeyNotFoundException();
        await repository.DeleteBook(bookId);
    }
    public async Task<Book?> GetBookById(Guid bookId)
    {   
        return await repository.GetBookById(bookId);
    }
    public async Task<IReadOnlyList<Book>> SearchBook(string searchTerm)
    {   
        return await repository.SearchBook(searchTerm);
    }
    public async Task<IReadOnlyList<Book>> GetBooksByStatus(Book.BookStatus status)
    {
        return await repository.GetBooksByStatus(status);
    }
    public async Task ChangeStatus(Guid bookId, Book.BookStatus status)
    {
        if(await repository.GetBookById(bookId) == null)
            throw new KeyNotFoundException($"Book with ID: {bookId} not found");
        await repository.ChangeStatus(bookId, status);
    }
}