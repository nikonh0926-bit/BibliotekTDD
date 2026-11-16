namespace Bibliotek.Core.Repository;

public interface IBookRepository
{
    public Task AddBook(Book book);
    public Task<IReadOnlyList<Book>> GetAll();
    public Task<Book.BookStatus> CheckAvailability(Guid bookId);
    public Task BorrowBook(Guid bookId);
    public Task ReturnBook(Guid bookId);
    public Task<Book> UpdateBook(Guid bookId, Book book);
    public Task DeleteBook(Guid bookId);
    public Task<Book?> GetBookById(Guid Id);
    public Task<IReadOnlyList<Book>> SearchBook(string searchTerm);
    public Task<IReadOnlyList<Book>> GetBooksByStatus(Book.BookStatus status);
    public Task ChangeStatus(Guid Id, Book.BookStatus status);
}