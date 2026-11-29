using LocalBites.Api.Models;

namespace LocalBites.Api.Repositories;

public interface IRepository<T> where T : Resource
{
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<T?> GetAsync(string id, CancellationToken ct = default);
    Task<bool> CreateAsync(T item, CancellationToken ct = default);
    Task<bool> ReplaceAsync(T item, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}
