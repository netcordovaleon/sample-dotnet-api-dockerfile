using Microsoft.AspNetCore.Mvc;
using MyApi.Models;
using MyApi.Repositories;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : Controller
    {
        private readonly IItemRepository _repo;


        public ItemsController(IItemRepository repo)
        {
            _repo = repo;
        }


        // GET: api/items
        [HttpGet]
        public ActionResult<IEnumerable<Item>> GetAll()
        {
            return Ok(_repo.GetAll());
        }


        // GET: api/items/{id}
        [HttpGet("{id:int}")]
        public ActionResult<Item> GetById(int id)
        {
            var item = _repo.GetById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }


        // POST: api/items
        [HttpPost]
        public ActionResult<Item> Create([FromBody] Item item)
        {
            var created = _repo.Add(item);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }


        // PUT: api/items/{id}
        [HttpPut("{id:int}")]
        public ActionResult Update(int id, [FromBody] Item item)
        {
            if (id != item.Id) return BadRequest("El id de la ruta y del body deben coincidir");
            var updated = _repo.Update(item);
            if (!updated) return NotFound();
            return NoContent();
        }
    }
}
