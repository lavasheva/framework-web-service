
using Task1Framework.Models;

namespace Task1Framework.Services;

public class ItemRepository
{
    private readonly List<Item> _items = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public List<Item> GetAll() => _items;

    public Item? Get(int id) => _items.FirstOrDefault(i => i.Id == id);

    public Item Create(Item item)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
            throw new ArgumentException("Name must not be empty");

        if (item.Price < 0)
            throw new ArgumentException("Price must be non-negative");

        lock(_lock)
        {
            item.Id = _nextId++;
            _items.Add(item);
        }

        return item;
    }
}
