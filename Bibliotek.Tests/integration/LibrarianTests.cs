using Bibliotek.Core.Repository;
using Bibliotek.Core.Service;
using Bibliotek.Api.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Bibliotek.Tests;

public class LibrarianTests
{
    [Fact]
    public async Task AddTwoBooks_GetAllBooksReturns200Ok()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");
        Book cherryBlossomwAfterWintervol2 = new Book("Cherry Blossoms after winter");

        await controller.AddBook(cherryBlossomwAfterWintervol1);
        await controller.AddBook(cherryBlossomwAfterWintervol2);

        var result = await controller.GetAllBooks();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var booksResult = Assert.IsAssignableFrom<IReadOnlyList<Book>>(okResult.Value);

        Assert.Equal(2, booksResult.Count);
    }
    [Fact]
    public async Task GetBookById_ReturnsBookAnd200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await controller.AddBook(cherryBlossomwAfterWintervol1);

        var result = Assert.IsType<OkObjectResult>(await controller.GetBookById(cherryBlossomwAfterWintervol1.Id));

        Book? returned = result.Value as Book;

        Assert.Equal(cherryBlossomwAfterWintervol1, returned);
    }
    [Fact]
    public async Task GetBookById_UnkownReturns404()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);

        Assert.IsType<NotFoundResult>(await controller.GetBookById(Guid.NewGuid()));
    }
    [Fact]
    public async Task UpdateBook_ReturnsUpdatedBookAnd200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await controller.AddBook(cherryBlossomwAfterWintervol1);
        Book update = new Book("New name");

        var result = await controller.UpdateBook(
        cherryBlossomwAfterWintervol1.Id, update);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        Book updatedBook = Assert.IsType<Book>(okResult.Value);

        Assert.Equal(update.Name, updatedBook.Name);
    }
    [Fact]
    public async Task UpdateBook_NotFoundReturns404()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);
        
        var result = await controller.UpdateBook(Guid.NewGuid(), new Book("name"));

        Assert.IsType<NotFoundResult>(result.Result);
    }


    [Fact]
    public async Task DeleteBook_DeletesAndReturns200Ok()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await controller.AddBook(cherryBlossomwAfterWintervol1);

        Assert.IsType<OkObjectResult>(await controller.GetBookById(cherryBlossomwAfterWintervol1.Id));

        Assert.IsType<OkResult>(await controller.DeleteBook(cherryBlossomwAfterWintervol1.Id));

        Assert.IsType<NotFoundResult>(await controller.GetBookById(cherryBlossomwAfterWintervol1.Id));
    }
    [Fact]
    public async Task DeleteBook_BookNotFoundReturns404()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);

        Assert.IsType<NotFoundResult>(await controller.DeleteBook(Guid.NewGuid()));
    }
    [Fact]
    public async Task GetBooksByStatus_ReturnsAllAvailableBooksAnd200Ok()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);


        List<Book> books = new List<Book>
        {
            new Book("book"),
            new Book("book"),
            new Book("book"),
            new Book("book"),
            new Book("book"),
            new Book("book"),
        };
        foreach (Book book in books)
            await controller.AddBook(book);

        foreach (Book book in books.Take(3))
        {
            await service.ChangeStatus(
                book.Id,
                Book.BookStatus.Unavailable
            );
        }

        var result = await controller.GetBooksByStatus(Book.BookStatus.Unavailable);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var booksResult = Assert.IsAssignableFrom<IReadOnlyList<Book>>(okResult.Value);

        Assert.Equal(3, booksResult.Count);
    }
    [Fact]
    public async Task GetBooksByStatus_NoMatchesReturnsEmptyListAnd200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);


        List<Book> books = new List<Book>
        {
            new Book("book"),
            new Book("book"),
            new Book("book"),
            new Book("book"),
            new Book("book"),
            new Book("book"),
        };
        foreach (Book book in books)
            await controller.AddBook(book);

        var result = await controller.GetBooksByStatus(Book.BookStatus.Unavailable);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var booksResult = Assert.IsAssignableFrom<IReadOnlyList<Book>>(okResult.Value);

        Assert.Empty(booksResult);
    }
    [Fact]
    public async Task SearchBooks()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController controller = new LibrarianController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await controller.AddBook(cherryBlossomwAfterWintervol1);

        var result = Assert.IsType<OkObjectResult>(await controller.GetBooksBygeneric("Cherry Blossoms after winter"));

        var booksResult = Assert.IsAssignableFrom<IReadOnlyList<Book>>(result.Value);

        Assert.Contains(cherryBlossomwAfterWintervol1, booksResult);
    }
}