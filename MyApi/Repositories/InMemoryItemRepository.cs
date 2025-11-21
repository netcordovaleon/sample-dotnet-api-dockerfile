using MyApi.Models;

namespace MyApi.Repositories
{
    public interface IItemRepository
    {
        IEnumerable<Item> GetAll();
        Item? GetById(int id);
        Item Add(Item item);
        bool Update(Item item);
    }
    public class InMemoryItemRepository : IItemRepository
    {
        private readonly List<Item> _items = new();
        private int _nextId = 1;


        public InMemoryItemRepository()
        {
        // Datos iniciales
        _items.Add(new Item { Id = _nextId++, Name = "Lapicero", Price = 1.2m });
        _items.Add(new Item { Id = _nextId++, Name = "Cuaderno", Price = 3.5m });
        }


        public IEnumerable<Item> GetAll() => _items;


        public Item? GetById(int id) => _items.FirstOrDefault(i => i.Id == id);


        public Item Add(Item item)
        {
        item.Id = _nextId++;
        _items.Add(item);
        return item;
        }


        public bool Update(Item item)
        {
        var existing = GetById(item.Id);
        if (existing == null) return false;
        existing.Name = item.Name;
        existing.Price = item.Price;
        return true;
        }
    }
}
