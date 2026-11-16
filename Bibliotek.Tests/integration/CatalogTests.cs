using Bibliotek.Core.Repository;
using Bibliotek.Core.Service;
using Bibliotek.Api.Controllers;
using Microsoft.AspNetCore.Mvc;


namespace Bibliotek.Tests;

public class CatalogTests
{
    [Fact]
    public async Task GetAll_ReturnsAllAnd200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController librarian = new LibrarianController(service);
        CatalogController catalog = new CatalogController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");
        Book cherryBlossomwAfterWintervol2 = new Book("Cherry Blossoms after winter");

        await librarian.AddBook(cherryBlossomwAfterWintervol1);
        await librarian.AddBook(cherryBlossomwAfterWintervol2);

        var result = await catalog.GetAllBooks();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var booksResult = Assert.IsAssignableFrom<IReadOnlyList<Book>>(okResult.Value);

        Assert.Equal(2, booksResult.Count);
    }


    [Fact]
    public async Task GetAvailableBooks_ReturnsAvailableAnd200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController librarian = new LibrarianController(service);
        CatalogController catalog = new CatalogController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");
        Book cherryBlossomwAfterWintervol2 = new Book("Cherry Blossoms after winter");

        await librarian.AddBook(cherryBlossomwAfterWintervol1);
        await librarian.AddBook(cherryBlossomwAfterWintervol2);

        var result = await catalog.GetAvailable();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var booksResult = Assert.IsAssignableFrom<IReadOnlyList<Book>>(okResult.Value);

        Assert.Equal(2, booksResult.Count);
    }


    [Fact]
    public async Task GetBookById_ReturnsBookAnd200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController librarian = new LibrarianController(service);
        CatalogController catalog = new CatalogController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await librarian.AddBook(cherryBlossomwAfterWintervol1);

        var result = await catalog.GetBookById(cherryBlossomwAfterWintervol1.Id);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        Assert.Equal(cherryBlossomwAfterWintervol1, okResult.Value);
    }
    [Fact]
    public async Task GetBookById_UnknownReturns404()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        CatalogController catalog = new CatalogController(service);

        Assert.IsType<NotFoundResult>(await catalog.GetBookById(Guid.NewGuid()));
    }


    [Fact]
    public async Task SearchBooks_Returns200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController librarian = new LibrarianController(service);
        CatalogController catalog = new CatalogController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");
        Book cherryBlossomwAfterWintervol2 = new Book("Cherry Blossoms after winter");

        await librarian.AddBook(cherryBlossomwAfterWintervol1);
        await librarian.AddBook(cherryBlossomwAfterWintervol2);

        var result = await catalog.SearchBook("cherry wiNter");

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var booksResult = Assert.IsAssignableFrom<IReadOnlyList<Book>>(okResult.Value);

        Assert.Equal(2, booksResult.Count);
    }


    [Fact]
    public async Task CheckAvailability_ReturnsStatusAnd200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController librarian = new LibrarianController(service);
        CatalogController catalog = new CatalogController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await librarian.AddBook(cherryBlossomwAfterWintervol1);

        var result = Assert.IsType<OkObjectResult>(await catalog.CheckAvailability(cherryBlossomwAfterWintervol1.Id));
        Assert.Equal(Book.BookStatus.Available, result.Value);
    }


    [Fact]
    public async Task BorrowBook_ChangesStatusAndReturns200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController librarian = new LibrarianController(service);
        CatalogController catalog = new CatalogController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await librarian.AddBook(cherryBlossomwAfterWintervol1);
        Assert.IsType<OkObjectResult>(await catalog.BorrowBook(cherryBlossomwAfterWintervol1.Id));
    }
    [Fact]
    public async Task BorrowUnavailableBook_Returns409()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController librarian = new LibrarianController(service);
        CatalogController catalog = new CatalogController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await librarian.AddBook(cherryBlossomwAfterWintervol1);
        Assert.IsType<OkObjectResult>(await catalog.BorrowBook(cherryBlossomwAfterWintervol1.Id));

        Assert.IsType<ConflictResult>(await catalog.BorrowBook(cherryBlossomwAfterWintervol1.Id));
    }


    [Fact]
    public async Task ReturnBook_ChangesStatusAndReturns200()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        LibrarianController librarian = new LibrarianController(service);
        CatalogController catalog = new CatalogController(service);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await librarian.AddBook(cherryBlossomwAfterWintervol1);
        await catalog.BorrowBook(cherryBlossomwAfterWintervol1.Id);

        Assert.IsType<OkObjectResult>(await catalog.ReturnBook(cherryBlossomwAfterWintervol1.Id));
    }
    [Fact]
    public async Task ReturnNonExistentBook_Returns409()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);
        CatalogController catalog = new CatalogController(service);

        Assert.IsType<ConflictResult>(await catalog.ReturnBook(Guid.NewGuid()));
    }
}