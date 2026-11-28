
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Library.Models;
using Library.Services;

namespace LibraryTests;

[TestClass]
public class LibraryServiceTests
{
    private string? tempDirectory;

    [TestCleanup]
    public void Cleanup()
    {
        if (tempDirectory != null && Directory.Exists(tempDirectory))
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [TestMethod]
    public void ReadBooks_LoadsBooksFromCsv()
    {
        string folder = CreateTestFolder();

        // Arrange
        File.WriteAllText(
            Path.Combine(folder, "Books.csv"),
            "1,Test Book,Test Author,1234567890"
        );

        // Act
        var service = new LibraryService(folder);

        // Assert
        Assert.IsNotNull(service.GetBook(1));
        Assert.AreEqual("Test Book", service.GetBook(1)!.Title);
        Assert.AreEqual("Test Author", service.GetBook(1)!.Author);
    }

    [TestMethod]
    public void AddBook_AddsBook()
    {
        string folder = CreateTestFolder();

        // Arrange
        var service = new LibraryService(folder);
        var book = new Book
        {
            Title = "Test Book",
            Author = "Test Author",
            ISBN = "1234567890"
        };

        // Act
        service.AddBook(book);

        // Assert
        Assert.IsNotNull(service.GetBook(book.Id));
        Assert.AreEqual("Test Book", service.GetBook(book.Id)!.Title);
        Assert.AreEqual(1, File.ReadAllLines(
            Path.Combine(folder, "Books.csv")).Length);
    }

    [TestMethod]
    public void EditBook_UpdatesBook()
    {
        string folder = CreateTestFolder();

        // Arrange
        var service = new LibraryService(folder);
        var book = new Book
        {
            Title = "Original Title",
            Author = "Test Author",
            ISBN = "1234567890"
        };
        service.AddBook(book);

        // Act
        service.EditBook(new Book
        {
            Id = book.Id,
            Title = "Updated Title",
            Author = "Updated Author",
            ISBN = "9876543210"
        });

        // Assert
        Assert.AreEqual("Updated Title", service.GetBook(book.Id)!.Title);
        Assert.AreEqual("Updated Author", service.GetBook(book.Id)!.Author);
        Assert.AreEqual("9876543210", service.GetBook(book.Id)!.ISBN);
    }

    [TestMethod]
    public void DeleteBook_RemovesBook()
    {
        string folder = CreateTestFolder();

        // Arrange
        var service = new LibraryService(folder);
        var book = new Book
        {
            Title = "Book to Delete",
            Author = "Test Author",
            ISBN = "1234567890"
        };
        service.AddBook(book);

        // Act
        service.DeleteBook(book.Id);

        // Assert
        Assert.IsNull(service.GetBook(book.Id));
        Assert.AreEqual(0, File.ReadAllLines(
            Path.Combine(folder, "Books.csv")).Length);
    }

    [TestMethod]
    public void AddUser_AddsUser()
    {
        string folder = CreateTestFolder();

        // Arrange
        var service = new LibraryService(folder);
        var user = new User
        {
            Name = "Test User",
            Email = "test@example.com"
        };

        // Act
        service.AddUser(user);

        // Assert
        Assert.IsNotNull(service.GetUser(user.Id));
        Assert.AreEqual("Test User", service.GetUser(user.Id)!.Name);
        Assert.AreEqual(1, File.ReadAllLines(
            Path.Combine(folder, "Users.csv")).Length);
    }

    [TestMethod]
    public void EditUser_UpdatesUser()
    {
        string folder = CreateTestFolder();

        // Arrange
        var service = new LibraryService(folder);
        var user = new User
        {
            Name = "Original User",
            Email = "original@example.com"
        };
        service.AddUser(user);

        // Act
        service.EditUser(new User
        {
            Id = user.Id,
            Name = "Updated User",
            Email = "updated@example.com"
        });

        // Assert
        Assert.AreEqual("Updated User", service.GetUser(user.Id)!.Name);
        Assert.AreEqual("updated@example.com", service.GetUser(user.Id)!.Email);
    }

    [TestMethod]
    public void DeleteUser_RemovesUser()
    {
        string folder = CreateTestFolder();

        // Arrange
        var service = new LibraryService(folder);
        var user = new User
        {
            Name = "User to Delete",
            Email = "delete@example.com"
        };
        service.AddUser(user);

        // Act
        service.DeleteUser(user.Id);

        // Assert
        Assert.IsNull(service.GetUser(user.Id));
        Assert.AreEqual(0, File.ReadAllLines(
            Path.Combine(folder, "Users.csv")).Length);
    }

    [TestMethod]
    public void EditBook_InvalidId_DoesNotChangeBooks()
    {
        string folder = CreateTestFolder();

        // Arrange
        var service = new LibraryService(folder);
        var book = new Book
        {
            Title = "Original Title",
            Author = "Test Author",
            ISBN = "1234567890"
        };
        service.AddBook(book);

        // Act
        service.EditBook(new Book
        {
            Id = 999,
            Title = "Wrong Title",
            Author = "Wrong Author",
            ISBN = "0000000000"
        });

        // Assert
        Assert.AreEqual("Original Title", service.GetBook(book.Id)!.Title);
        Assert.IsNull(service.GetBook(999));
    }

    [TestMethod]
    public void DeleteBook_InvalidId_KeepsBook()
    {
        string folder = CreateTestFolder();

        // Arrange
        var service = new LibraryService(folder);
        var book = new Book
        {
            Title = "Keep This Book",
            Author = "Test Author",
            ISBN = "1234567890"
        };
        service.AddBook(book);

        // Act
        service.DeleteBook(999);

        // Assert
        Assert.IsNotNull(service.GetBook(book.Id));
        Assert.AreEqual(1, File.ReadAllLines(
            Path.Combine(folder, "Books.csv")).Length);
    }

    private string CreateTestFolder()
    {
        string folder = Path.Combine(
            Path.GetTempPath(),
            "LibraryTests_" + Guid.NewGuid()
        );

        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "Books.csv"), "");
        File.WriteAllText(Path.Combine(folder, "Users.csv"), "");

        tempDirectory = folder;

        return folder;
    }
}
