namespace LibararyApi.Repositories;

using LibararyApi.Models;

public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _books;

    public InMemoryBookRepository()
    {
        _books = new List<Book>
        {
            new Book { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Title = "Clean Code", Author = "Robert C. Martin", ISBN = "978-0132350884", PublishedYear = 2008, IsAvailable = true },
            new Book { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "978-0201616224", PublishedYear = 1999, IsAvailable = true }
        };
    }

    public IEnumerable<Book> GetAll() => _books;

    public Book? GetById(Guid id) => _books.FirstOrDefault(b => b.Id == id);

    public Book Add(Book book)
    {
        var newBook = book with { Id = Guid.NewGuid() };
        _books.Add(newBook);
        return newBook;
    }

    public bool Update(Book book)
    {
        var idx = _books.FindIndex(b => b.Id == book.Id);
        if (idx == -1) return false;
        _books[idx] = book;
        return true;
    }

    public bool Delete(Guid id) => _books.RemoveAll(b => b.Id == id) > 0;
}