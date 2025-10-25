namespace LibararyApi.Repositories;

using LibararyApi.Models;

public interface IBookRepository
{
    IEnumerable<Book> GetAll();
    Book? GetById(Guid id);
    Book Add(Book book);
    bool Update(Book book);
    bool Delete(Guid id);
}