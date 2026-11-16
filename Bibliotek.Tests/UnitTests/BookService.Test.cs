using Bibliotek.Api.Dto;
using Bibliotek.Core.Repository;
using Bibliotek.Core.Service;

namespace Bibliotek.Tests;

public class BookServiceTests
{
    [Fact]
    public async Task TestAdd_AndGetAll()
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

        var result = Assert.IsAssignableFrom<IReadOnlyList<Book>>(
            await service.SearchBook("Cherry Blossoms after winter")
        );

        Assert.Contains(cherryBlossomwAfterWintervol1, result);
    }
    [Fact]
    public async Task TestSearchBook_CaseSensitive()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await service.AddBook(cherryBlossomwAfterWintervol1);

        var result = Assert.IsAssignableFrom<IReadOnlyList<Book>>(
            await service.SearchBook("Cherry Blossoms AFTER winter")
        );

        Assert.Contains(cherryBlossomwAfterWintervol1, result);
    }
    [Fact]
    public async Task TestSearchBook_NoMatching()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await service.AddBook(cherryBlossomwAfterWintervol1);

        var result = Assert.IsAssignableFrom<IReadOnlyList<Book>>(
            await service.SearchBook("This does not exist")
        );

        Assert.Empty(result);
    }
    [Fact]
    public async Task TestSearch_PartialMatch()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");

        await service.AddBook(cherryBlossomwAfterWintervol1);

        var result = Assert.IsAssignableFrom<IReadOnlyList<Book>>(
            await service.SearchBook("Cherry winter")
        );

        Assert.Contains(cherryBlossomwAfterWintervol1, result);
    }

    [Fact]
    public async Task TestChangeStatus()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter");
        await service.AddBook(cherryBlossomwAfterWintervol1);

        await service.ChangeStatus(cherryBlossomwAfterWintervol1.Id, Book.BookStatus.Unavailable);
        var action = await service.CheckAvailability(cherryBlossomwAfterWintervol1.Id);

        Assert.Equal(Book.BookStatus.Unavailable, action);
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

        foreach (Book book in books.Take(3))
        {
            await service.ChangeStatus(
                book.Id,
                Book.BookStatus.Unavailable
            );
        }

        var result = await service.GetBooksByStatus(Book.BookStatus.Unavailable);        

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task TestUpdateBook_ReturnsUpdatedBook()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        Book cherryBlossomwAfterWintervol1 = new Book("Cherry Blossoms after winter vol.1");
        
        Book cherryBlossomwAfterWintervol2 = new Book("this text is different");

        await service.AddBook(cherryBlossomwAfterWintervol1);

        var result = await service.UpdateBook(cherryBlossomwAfterWintervol1.Id, cherryBlossomwAfterWintervol2);

        Assert.Equal(cherryBlossomwAfterWintervol1.Id, result.Id);
        Assert.Equal(cherryBlossomwAfterWintervol2.Name, result.Name);
    }
    [Fact]
    public async Task TestUpdate_NonExistantBook()
    {
        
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
    public async Task TestDelete_NonExistentBook()
    {
        IBookRepository repository = new FakeBookRepository();
        IBookService service = new BookService(repository);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.DeleteBook(Guid.NewGuid()));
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
    public async Task TestBorrowBookNotFound()
    {
        FakeBookRepository fakeBookRepository = new FakeBookRepository();
        BookService bookService = new BookService(fakeBookRepository);
        Book book1 = new Book("Hunger games");

        await bookService.AddBook(book1);

        Assert.Equal(Book.BookStatus.Available, await bookService.CheckAvailability(book1.Id));

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => bookService.BorrowBook(Guid.NewGuid())
        );
    }
    [Fact]
    public async Task TestBorrowBook_AlreadyBorrowed()
    {
        FakeBookRepository fakeBookRepository = new FakeBookRepository();
        BookService bookService = new BookService(fakeBookRepository);
        Book book1 = new Book("Hunger games");

        await bookService.AddBook(book1);
        await bookService.ChangeStatus(book1.Id, Book.BookStatus.Unavailable);

        Assert.Equal(Book.BookStatus.Unavailable, await bookService.CheckAvailability(book1.Id));

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => bookService.BorrowBook(Guid.NewGuid())
        );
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
    public async Task TestReturn_AvailableBook()
    {
        FakeBookRepository fakeBookRepository = new FakeBookRepository();
        BookService bookService = new BookService(fakeBookRepository);
        Book book1 = new Book("Hunger games");

        await bookService.AddBook(book1);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => bookService.ReturnBook(Guid.NewGuid())
        );
    }

}
