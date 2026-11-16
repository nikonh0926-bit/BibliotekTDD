using Microsoft.AspNetCore.Mvc;

namespace Bibliotek.Api.Controllers;

public class CatalogController(IBookService service) : ControllerBase 
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetAllBooks()
    {
        try
        {
            return Ok(await service.GetAll());
        }
        catch
        {
            return StatusCode(500);
        }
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
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetAvailable()
    {
        throw new NotImplementedException();
    }
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> SearchBook(string searchTerm)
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