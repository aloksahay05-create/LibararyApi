namespace LibararyApi.Services;

using LibararyApi.Models;
using LibararyApi.Repositories;
                    
public class BookService : IBookService
{
    private readonly IBookRepository _repo;

    public BookService(IBookRepository repo) => _repo = repo;

    public IEnumerable<Book> GetAll() => _repo.GetAll();

    public Book? GetById(Guid id) => _repo.GetById(id);

    public Book Create(Book book) => _repo.Add(book);

    public bool Update(Book book) => _repo.Update(book);

    public bool Delete(Guid id) => _repo.Delete(id);
}