using Bibliotek.Core.Repository;

namespace Bibliotek.Core.Service;

public class BookService(IBookRepository repository)
{

    public async Task AddBook(string Name)
    {
        
       await repository.AddBook(new Book(Name));
    }
    public async Task<IReadOnlyList<Book>> GetAll(Guid userId)
    {
        List<Book> books = new (await repository.GetAll(userId));
        return books;
    }

    public async Task<Book.BookStatus> CheckAvailability(Guid bookId, Guid userId) // returns the status of the book
    {
        return await repository.CheckAvailability(bookId, userId);
    }
    public async Task BorrowBook(Guid bookId, Guid userId)
    {
        if(await repository.GetBookById(bookId, userId) == null)
            throw new KeyNotFoundException();
        else if(await repository.CheckAvailability(bookId, userId) == Book.BookStatus.Unavailable)
            throw new Exception($"Book with Id:{bookId} not available");
        await repository.BorrowBook(bookId, userId);
    }
    public async Task ReturnBook(Guid bookId, Guid userId)
    {
        if(await repository.GetBookById(bookId, userId) == null)
            throw new KeyNotFoundException();
        else if(await repository.CheckAvailability(bookId, userId) == Book.BookStatus.Available)
            throw new Exception($"Book with Id:{bookId} is already available");
        await repository.ReturnBook(bookId, userId);
    }
        public async Task<Book> UpdateBook(Guid bookId, Book book, Guid userId)
    {
        if(await repository.GetBookById(bookId, userId) == null)
            throw new KeyNotFoundException();
        return await repository.UpdateBook(bookId, book, userId);
    }
    public async Task DeleteBook(Guid bookId, Guid userId)
    {   
        if(await repository.GetBookById(bookId, userId) == null)
            throw new KeyNotFoundException();
        await repository.DeleteBook(bookId, userId);
    }
    public async Task<Book?> GetBookById(Guid bookId, Guid userId)
    {   
        return await repository.GetBookById(bookId, userId);
    }
    public async Task<IReadOnlyList<Book>> SearchBook(string searchTerm, Guid userId)
    {   
        return await repository.SearchBook(searchTerm, userId);
    }
    public async Task<IReadOnlyList<Book>> GetBooksByStatus(Book.BookStatus status, Guid userId)
    {
        return await repository.GetBooksByStatus(status, userId);
    }
    public async Task ChangeStatus(Guid bookId, Book.BookStatus status, Guid userId)
    {
        if(await repository.GetBookById(bookId, userId) == null)
            throw new KeyNotFoundException($"Book with ID: {bookId} not found");
        await repository.ChangeStatus(bookId, status, userId);
    }
}