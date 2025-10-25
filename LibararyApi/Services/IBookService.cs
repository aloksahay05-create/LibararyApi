namespace LibararyApi.Services;

using LibararyApi.Models;

public interface IBookService
{
    IEnumerable<Book> GetAll();
    Book? GetById(Guid id);
    Book Create(Book book);
    bool Update(Book book);
    bool Delete(Guid id);
}