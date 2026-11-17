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
        try
        {
            Book? book = await service.GetBookById(id);
            if(book == null)
                return NotFound();
            return Ok(book);
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpGet]
    public async Task<ActionResult<Book.BookStatus>> CheckAvailability(Guid id)
    {
        try
        {
            Book? book = await service.GetBookById(id);
            if(book == null)
                return NotFound();
            return Ok(book.Status);
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetAvailable()
    {
        try
        {
            return Ok(await service.GetBooksByStatus(Book.BookStatus.Available));
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> SearchBook(string searchTerm)
    {
        try
        {
            return Ok(await service.SearchBook(searchTerm));
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpPost]
    public async Task<ActionResult> BorrowBook(Guid id)
    {
        try
        {
            Book? book = await service.GetBookById(id);
            if(book == null)
                return NotFound();
            else if(book.Status == Book.BookStatus.Unavailable)
                return Conflict();
            await service.BorrowBook(id);
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpPost]
    public async Task<ActionResult> ReturnBook(Guid id)
    {
        try
        {
            if(await service.GetBookById(id) == null)
                return Conflict();
            await service.ReturnBook(id);
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
}