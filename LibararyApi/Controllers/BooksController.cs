namespace LibararyApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using LibararyApi.Models;
using LibararyApi.Services;
using LibararyApi.Repositories;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;

    private readonly IBookRepository _bookrepositery;

    public BooksController(IBookService service, IBookRepository serivetest)
    {
        _service = service;
        _bookrepositery = serivetest;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Book>>Get()
    {

        _bookrepositery.GetAll();
        return Ok(_service.GetAll());
            
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Book> Get(Guid id)
    {
        var book = _service.GetById(id);
        if (book is null) return NotFound();
        return Ok(book);
    }

    [HttpPost]
    public ActionResult<Book> Post([FromBody] Book book)
    {
        var created = _service.Create(book);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Put(Guid id, [FromBody] Book book)
    {
        if (id != book.Id) return BadRequest();
        if (!_service.Update(book)) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        if (!_service.Delete(id)) return NotFound();
        return NoContent();
    }
}