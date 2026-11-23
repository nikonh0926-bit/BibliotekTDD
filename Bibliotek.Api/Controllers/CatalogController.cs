using Bibliotek.Core.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Bibliotek.Api.Controllers;

[ApiController]
[Route("Catalog")]
public class CatalogController(IBookRepository service) : ControllerBase 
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
    [HttpGet("GetById/{id:Guid}")]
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
    [HttpGet("CheckAvailability/{id:Guid}")]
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
    [HttpGet("GetAvailable")]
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
    [HttpGet("search")]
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
    [HttpPost("{id:Guid}/borrow")]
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
    [HttpPost("{id:Guid}/return")]
    public async Task<ActionResult> ReturnBook(Guid id)
    {
        try
        {
            Book? book = await service.GetBookById(id);
            if(book == null)
                return NotFound();
            else if(book.Status == Book.BookStatus.Available)
                return Conflict();
            else
                await service.ReturnBook(id);
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
}