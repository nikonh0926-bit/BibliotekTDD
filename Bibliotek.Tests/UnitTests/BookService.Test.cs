using Bibliotek.Api.Dto;
using Bibliotek.Core.Repository;
using Bibliotek.Core.Service;

namespace Bibliotek.Tests;

public class BibliotekTests
{
    [Fact]
    public async Task TestAddBook()
    {
        FakeBookRepository fakeBookRepository = new FakeBookRepository();
        BookService bookService = new BookService(fakeBookRepository);

        Book book1 = new Book("Hunger games");
        Book book2 = new Book("Fifty shades of gray");

        await bookService.AddBook(book1);
        await bookService.AddBook(book2);

        Assert.Equal(2, (await bookService.GetAll()).Count);
    }

    [Fact]
    public async Task TestGetAll()
    {
        FakeBookRepository fakeBookRepository = new FakeBookRepository();
        BookService bookService = new BookService(fakeBookRepository);

        Book book1 = new Book("Hunger games");
        Book book2 = new Book("Fifty shades of gray");

        await bookService.AddBook(book1);
        await bookService.AddBook(book2);

        Assert.Equal(2, (await bookService.GetAll()).Count);
    }

    [Fact]
    public async Task TestGetBookById()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await service.AddBook(cherryBlossomwAfterWintervol1);

        Assert.Equal(cherryBlossomwAfterWintervol1, await service.GetBookById(cherryBlossomwAfterWintervol1.Id));
    }

    [Fact]
    public async Task TestSearchBook()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await service.AddBook(cherryBlossomwAfterWintervol1);

        var result = Assert.IsType<List<Book>>(await service.SearchBook("Cherry Blossoms after winter"));

        Assert.Contains(cherryBlossomwAfterWintervol1, result);
    }

    [Fact]
    public async Task TestGetBooksByStatus()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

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
            await service.AddBook(book);

        books.Take(3).Select(book =>
            service.ChangeStatus(book.Id, Book.BookStatus.Unavailable)
        );   

        var Result = Assert.IsType<List<Book>>(service.GetBooksByStatus(Book.BookStatus.Unavailable));

        Assert.Equal(3, Result.Count());
    }

    [Fact]
    public async Task TestUpdateBook_ReturnsUpdatedBook()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter vol.1");
        
        Book cherryBlossomwAfterWintervol2 = new Book("Cherry Blossoms after winter vol.2");

        await service.AddBook(cherryBlossomwAfterWintervol1);

        var result = Assert.IsType<Book>(service.UpdateBook(cherryBlossomwAfterWintervol1.Id, cherryBlossomwAfterWintervol2));

        Assert.Equal(cherryBlossomwAfterWintervol1, cherryBlossomwAfterWintervol2);

    }

    [Fact]
    public async Task TestDeleteBook()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter vol.1");

        await service.AddBook(cherryBlossomwAfterWintervol1);

        Assert.Contains(cherryBlossomwAfterWintervol1, await service.GetAll());

        await service.DeleteBook(cherryBlossomwAfterWintervol1.Id);

        Assert.DoesNotContain(cherryBlossomwAfterWintervol1, await service.GetAll());
    }

    [Fact]
    public async Task TestCheckAvailability()
    {
        FakeBookRepository fakeBookRepository = new FakeBookRepository();
        BookService bookService = new BookService(fakeBookRepository);
        Book book1 = new Book("Hunger games");

        await bookService.AddBook(book1);

        Assert.Equal(Book.BookStatus.Available, await bookService.CheckAvailability(book1.Id));

        Assert.Equal(Book.BookStatus.notFound, await bookService.CheckAvailability(Guid.NewGuid()));
    }

    [Fact]
    public async Task TestBorrowBook()
    {
        FakeBookRepository fakeBookRepository = new FakeBookRepository();
        BookService bookService = new BookService(fakeBookRepository);
        Book book1 = new Book("Hunger games");

        await fakeBookRepository.AddBook(book1);

        Assert.Equal(Book.BookStatus.Available, await bookService.CheckAvailability(book1.Id));

        await bookService.BorrowBook(book1.Id);

        Assert.Equal(Book.BookStatus.Unavailable, await bookService.CheckAvailability(book1.Id));
    }

    [Fact]
    public async Task TestReturnBook()
    {
        FakeBookRepository fakeBookRepository = new FakeBookRepository();
        BookService bookService = new BookService(fakeBookRepository);
        Book book1 = new Book("Hunger games");

        await bookService.AddBook(book1);
        await bookService.BorrowBook(book1.Id);

        Assert.Equal(Book.BookStatus.Unavailable, await bookService.CheckAvailability(book1.Id));

        await bookService.ReturnBook(book1.Id);

        Assert.Equal(Book.BookStatus.Available, await bookService.CheckAvailability(book1.Id));
    }

    [Fact]
    public async Task TestBorrowBookNotFound()
    {
        FakeBookRepository fakeBookRepository = new FakeBookRepository();
        BookService bookService = new BookService(fakeBookRepository);
        Book book1 = new Book("Hunger games");

        await bookService.AddBook(book1);

        Assert.Equal(Book.BookStatus.Available, await bookService.CheckAvailability(book1.Id));

        await Assert.ThrowsAsync<Exception>(async () => await bookService.BorrowBook(Guid.NewGuid()));
    }
}
