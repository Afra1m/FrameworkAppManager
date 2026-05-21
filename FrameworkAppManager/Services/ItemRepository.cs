using System.Collections.Concurrent;
using Task1Framework.Models;
using Task1Framework.Validators;

namespace Task1Framework.Services;

public class ItemRepository : IItemRepository
{
    private readonly ConcurrentDictionary<int, Item> _items = new();
    private int _nextId = 1;

    public Task<IEnumerable<Item>> GetAllAsync(string? nameFilter = null, string? sortBy = null)
    {
        var query = _items.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(nameFilter))
            query = query.Where(i => i.Name.Contains(nameFilter, StringComparison.OrdinalIgnoreCase));

        query = (sortBy?.ToLower()) switch
        {
            "name" => query.OrderBy(i => i.Name),
            "id"   => query.OrderBy(i => i.Id),
            _      => query.OrderBy(i => i.Id)
        };

        return Task.FromResult(query.ToList().AsEnumerable());
    }

    public Task<Item?> GetByIdAsync(int id)
    {
        _items.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task<Item> AddAsync(CreateItemRequest request)
    {
        var validationErrors = ItemValidator.Validate(request);
        if (validationErrors.Any())
            throw new ArgumentException(string.Join("; ", validationErrors));

        var id = Interlocked.Increment(ref _nextId);
        var item = new Item
        {
            Id = id,
            Name = request.Name.Trim(),
            Price = request.Price,
            Description = request.Description?.Trim()
        };

        if (!_items.TryAdd(id, item))
            throw new InvalidOperationException("Failed to add item due to concurrent conflict.");

        return Task.FromResult(item);
    }
}