using Microsoft.EntityFrameworkCore.InMemory;
using Bibliotek.Core.Repository;
using Bibliotek.Core.Service;
using Bibliotek.Api.Controllers;
using Bibliotek.Api.Dto;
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

        var result = Assert.IsType<OkObjectResult>(await controller.GetAllBooks());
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
        CreateBook update = new CreateBook("New name");

        var result = Assert.IsType<OkObjectResult>(await controller.UpdateBook(cherryBlossomwAfterWintervol1.Id, update));

        Book updatedBook = Assert.IsType<Book>(result.Value);

        Assert.NotNull(updatedBook.Name);
        Assert.Equal(update.Name, updatedBook.Name);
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

        Assert.IsType<OkObjectResult>(await controller.DeleteBook(cherryBlossomwAfterWintervol1.Id));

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

        books.Take(3).Select(book =>
            controller.ChangeStatus(book.Id, Book.BookStatus.Unavailable)
        );

        var result = Assert.IsType<OkObjectResult>(await controller.GetBooksByStatus(Book.BookStatus.Unavailable));

        List<Book> unavailableBooks = Assert.IsType<List<Book>>(result.Value);

        Assert.Equal(3, unavailableBooks.Count);
    }
}