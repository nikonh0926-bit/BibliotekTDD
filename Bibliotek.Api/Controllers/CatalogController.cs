using Microsoft.AspNetCore.Mvc;

namespace Bibliotek.Api.Controllers;

public class CatalogController : ControllerBase 
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetAllBooks()
    {
        throw new NotImplementedException();
    }
    [HttpGet]
    public async Task<ActionResult<Book>> GetBookById(Guid id)
    {
        throw new NotImplementedException();
    }
    [HttpGet]
    public async Task<ActionResult<Book.BookStatus>> CheckAvailability(Guid id)
    {
        throw new NotImplementedException();
    }
    [HttpPost]
    public async Task<ActionResult> BorrowBook(Guid id)
    {
        throw new NotImplementedException();
    }
    [HttpPost]
    public async Task<ActionResult> ReturnBook(Guid id)
    {
        throw new NotImplementedException();
    }
}