using Microsoft.AspNetCore.Mvc;
using Bibliotek.Api.Dto;
using Bibliotek.Core.Repository;

namespace Bibliotek.Api.Controllers;

[ApiController]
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
    public async Task<ActionResult<Book>> UpdateBook(Guid id, Book updatedBook)
    {
        try
        {
            if(await service.GetBookById(id) == null)
                return NotFound();
            return Ok(await service.UpdateBook(id, updatedBook));
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpDelete("{id:Guid}")]
    public async Task<ActionResult> DeleteBook(Guid id)
    {
        try
        {
            if(await service.GetBookById(id) == null)
                return NotFound();
            await service.DeleteBook(id);
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
    [HttpPatch("{id:Guid}/status")]
    public async Task<ActionResult> ChangeStatus(Guid id, Book.BookStatus status)
    {
        try
        {
            await service.ChangeStatus(id, status);
            return Ok();
        }
        catch
        {
            return StatusCode(500);
        }
    }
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
    [HttpGet("{id:Guid}")]
    public async Task<ActionResult> GetBookById(Guid id)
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
    [HttpGet("search")]
    public async Task<ActionResult> GetBooksBygeneric(string searchTerm)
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
    [HttpGet("status")]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetBooksByStatus(Book.BookStatus status)
    {
        try
        {
            return Ok(await service.GetBooksByStatus(status));
        }
        catch
        {
            return StatusCode(500);
        }
    }
}
