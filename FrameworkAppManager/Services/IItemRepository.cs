using Task1Framework.Models;

namespace Task1Framework.Services;

public interface IItemRepository
{
    Task<IEnumerable<Item>> GetAllAsync(string? nameFilter = null, string? sortBy = null);
    Task<Item?> GetByIdAsync(int id);
    Task<Item> AddAsync(CreateItemRequest request);
}