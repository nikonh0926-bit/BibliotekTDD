using Bibliotek.Core.Repository;

namespace Bibliotek.Core.Service;

public class BookService(IBookRepository repository) : IBookService
{

    public async Task AddBook(Book book)
    {
       await repository.AddBook(book);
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
        await repository.BorrowBook(bookId);
    }
    public async Task ReturnBook(Guid bookId)
    {
        await repository.ReturnBook(bookId);
    }
        public Task<Book> UpdateBook(Guid bookId, Book book)
    {
        throw new NotImplementedException();
    }
    public Task DeleteBook(Guid bookId)
    {   
        throw new NotImplementedException();
    }
    public Task<Book?> GetBookById(Guid Id)
    {   
        throw new NotImplementedException();
    }
    public Task<IReadOnlyList<Book>> SearchBook<T>(T searchTerm)
    {   
        throw new NotImplementedException();
    }
    public Task<IReadOnlyList<Book>> GetBooksByStatus(Book.BookStatus status)
    {
        throw new NotImplementedException();
    }
    public Task ChangeStatus(Guid Id, Book.BookStatus status)
    {
        throw new NotImplementedException();
    }
}