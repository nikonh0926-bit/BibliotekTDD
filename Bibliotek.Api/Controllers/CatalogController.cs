using Bibliotek.Core.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bibliotek.Api.Controllers;

[ApiController]
[Authorize]
[Route("Catalog")]
public class CatalogController(IBookRepository service) : ControllerBase 
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetAllBooks(Guid userId)
    {
        try
        {
            return Ok(await service.GetAll(userId));
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpGet("GetById/{id:Guid}")]
    public async Task<ActionResult<Book>> GetBookById(Guid id, Guid userId)
    {
        try
        {
            Book? book = await service.GetBookById(id, userId);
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
    public async Task<ActionResult<Book.BookStatus>> CheckAvailability(Guid id, Guid userId)
    {
        try
        {
            Book? book = await service.GetBookById(id, userId);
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
    public async Task<ActionResult<IReadOnlyList<Book>>> GetAvailable(Guid userId)
    {
        try
        {
            return Ok(await service.GetBooksByStatus(Book.BookStatus.Available, userId));
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<Book>>> SearchBook(string searchTerm, Guid userId)
    {
        try
        {
            return Ok(await service.SearchBook(searchTerm, userId));
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpPost("{id:Guid}/borrow")]
    public async Task<ActionResult> BorrowBook(Guid id, Guid userId)
    {
        try
        {
            Book? book = await service.GetBookById(id, userId);
            if(book == null)
                return NotFound();
            else if(book.Status == Book.BookStatus.Unavailable)
                return Conflict();
            await service.BorrowBook(id, userId);
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpPost("{id:Guid}/return")]
    public async Task<ActionResult> ReturnBook(Guid id, Guid userId)
    {
        try
        {
            Book? book = await service.GetBookById(id, userId);
            if(book == null)
                return NotFound();
            else if(book.Status == Book.BookStatus.Available)
                return Conflict();
            else
                await service.ReturnBook(id, userId);
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
}