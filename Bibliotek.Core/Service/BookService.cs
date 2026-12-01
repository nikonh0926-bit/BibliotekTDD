using Bibliotek.Core.Repository;

namespace Bibliotek.Core.Service;

public class BookService(IBookRepository repository)
{

    public async Task AddBook(string Name)
    {
        
       await repository.AddBook(new Book(Name));
    }
    public async Task<IReadOnlyList<Book>> GetAll(User user)
    {
        List<Book> books = new (await repository.GetAll(user.userId));
        return books;
    }

    public async Task<Book.BookStatus> CheckAvailability(Guid bookId, User user) // returns the status of the book
    {
        return await repository.CheckAvailability(bookId, user.userId);
    }
    public async Task BorrowBook(Guid bookId, User user)
    {
        if(await repository.GetBookById(bookId, user.userId) == null)
            throw new KeyNotFoundException();
        else if(await repository.CheckAvailability(bookId, user.userId) == Book.BookStatus.Unavailable)
            throw new Exception($"Book with Id:{bookId} not available");
        await repository.BorrowBook(bookId, user.userId);
    }
    public async Task ReturnBook(Guid bookId, User user)
    {
        if(await repository.GetBookById(bookId, user.userId) == null)
            throw new KeyNotFoundException();
        else if(await repository.CheckAvailability(bookId, user.userId) == Book.BookStatus.Available)
            throw new Exception($"Book with Id:{bookId} is already available");
        await repository.ReturnBook(bookId, user.userId);
    }
        public async Task<Book> UpdateBook(Guid bookId, Book book, User user)
    {
        if(await repository.GetBookById(bookId, user.userId) == null)
            throw new KeyNotFoundException();
        return await repository.UpdateBook(bookId, book, user.userId);
    }
    public async Task DeleteBook(Guid bookId, User user)
    {   
        if(await repository.GetBookById(bookId, user.userId) == null)
            throw new KeyNotFoundException();
        await repository.DeleteBook(bookId, user.userId);
    }
    public async Task<Book?> GetBookById(Guid bookId, User user)
    {   
        return await repository.GetBookById(bookId, user.userId);
    }
    public async Task<IReadOnlyList<Book>> SearchBook(string searchTerm, User user)
    {   
        return await repository.SearchBook(searchTerm, user.userId);
    }
    public async Task<IReadOnlyList<Book>> GetBooksByStatus(Book.BookStatus status, User user)
    {
        return await repository.GetBooksByStatus(status, user.userId);
    }
    public async Task ChangeStatus(Guid bookId, Book.BookStatus status, User user)
    {
        if(await repository.GetBookById(bookId, user.userId) == null)
            throw new KeyNotFoundException($"Book with ID: {bookId} not found");
        await repository.ChangeStatus(bookId, status, user.userId);
    }
}