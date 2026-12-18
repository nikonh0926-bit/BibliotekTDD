using Microsoft.AspNetCore.Mvc;
using Bibliotek.Api.Dto;
using Bibliotek.Core.Repository;
using Microsoft.AspNetCore.Authorization;

namespace Bibliotek.Api.Controllers;

[ApiController]
[Authorize]
[Route("Librarian")]
public class LibrarianController(IBookRepository service) : ControllerBase 
{
    [HttpPost]
    public async Task<ActionResult> AddBook(CreateBook book)
    {
        try
        {
            await service.AddBook(new Book(book.Name));
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpPut("{id:Guid}")]
    public async Task<ActionResult<Book>> UpdateBook(Guid id, Book updatedBook, Guid userId)
    {
        try
        {
            if(await service.GetBookById(id, userId) == null)
                return NotFound();
            return Ok(await service.UpdateBook(id, updatedBook, userId));
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpDelete("{id:Guid}")]
    public async Task<ActionResult> DeleteBook(Guid id, Guid userId)
    {
        try
        {
            if(await service.GetBookById(id, userId) == null)
                return NotFound();
            await service.DeleteBook(id, userId);
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpPatch("{id:Guid}/status")]
    public async Task<ActionResult> ChangeStatus(Guid id, Book.BookStatus status, Guid userId)
    {
        try
        {
            await service.ChangeStatus(id, status, userId);
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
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
    [HttpGet("{id:Guid}")]
    public async Task<ActionResult> GetBookById(Guid id, Guid userId)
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
    [HttpGet("search")]
    public async Task<ActionResult> GetBooksBygeneric(string searchTerm, Guid userId)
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
    [HttpGet("status")]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetBooksByStatus(Book.BookStatus status, Guid userId)
    {
        try
        {
            return Ok(await service.GetBooksByStatus(status, userId));
        }
        catch
        {
            return StatusCode(500);
        }
    }
}
