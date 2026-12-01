namespace Bibliotek.Core.Repository;

public interface IBookRepository
{
    public Task AddBook(Book book);
    public Task<IReadOnlyList<Book>> GetAll(Guid userId);
    public Task<Book.BookStatus> CheckAvailability(Guid bookId, Guid userId);
    public Task BorrowBook(Guid bookId, Guid userId);
    public Task ReturnBook(Guid bookId, Guid userId);
    public Task<Book> UpdateBook(Guid bookId, Book book, Guid userId);
    public Task DeleteBook(Guid bookId, Guid userId);
    public Task<Book?> GetBookById(Guid Id, Guid userId);
    public Task<IReadOnlyList<Book>> SearchBook(string searchTerm, Guid userId);
    public Task<IReadOnlyList<Book>> GetBooksByStatus(Book.BookStatus status, Guid userId);
    public Task ChangeStatus(Guid Id, Book.BookStatus status, Guid userId);
}