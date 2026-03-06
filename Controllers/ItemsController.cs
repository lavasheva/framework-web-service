
using Microsoft.AspNetCore.Mvc;
using Task1Framework.Models;
using Task1Framework.Services;

namespace Task1Framework.Controllers;

[ApiController]
[Route("api/items")]
public class ItemsController : ControllerBase
{
    private readonly ItemRepository _repo;

    public ItemsController(ItemRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_repo.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var item = _repo.Get(id);

        if (item == null)
            return NotFound(new { code="NOT_FOUND", message="Item not found" });

        return Ok(item);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Item item)
    {
        var created = _repo.Create(item);
        return Ok(created);
    }
}
