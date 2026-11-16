using Microsoft.AspNetCore.Mvc;
using Bibliotek.Api.Dto;

namespace Bibliotek.Api.Controllers;

public class LibrarianController(IBookService service) : ControllerBase 
{
    [HttpPost]
    public async Task<ActionResult> AddBook(Book book)
    {
        throw new NotImplementedException();
    }
    [HttpPost]
    public async Task<ActionResult<Book>> UpdateBook(Guid id, CreateBook updatedBook)
    {
        throw new NotImplementedException();
    }
    [HttpPost]
    public async Task<ActionResult> DeleteBook(Guid id)
    {
        throw new NotImplementedException();
    }
    [HttpPost]
    public async Task<ActionResult> ChangeStatus(Guid id, Book.BookStatus status)
    {
        throw new NotImplementedException();
    }
    [HttpGet]
    public async Task<ActionResult> GetAllBooks()
    {
        throw new NotImplementedException();
    }
    [HttpGet]
    public async Task<ActionResult> GetBookById(Guid id)
    {
        throw new NotImplementedException();
    }
    [HttpGet]
    public async Task<ActionResult> GetBooksBygeneric<T>(T searchTerm)
    {
        throw new NotImplementedException();
    }
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetBooksByStatus(Book.BookStatus status)
    {
        throw new NotImplementedException();
    }
}
