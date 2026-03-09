using SocialNet.Core.Interfaces;
using SocialNet.Core.Models;

namespace SocialNet.Core.Repositories;

/// <summary>
/// Санах ойд хадгалдаг ерөнхий Repository ийн хэрэгжүүлэлт.
/// Dictionary ашигласан шалтгаан: ID-аар хайхад O(1) буюу илүү хурдан.
///
/// 'where T : BaseEntity' хязгаарлалт нь T-д үргэлж Id байна гэдгийг баталгаажуулж өгнө.
/// </summary>
public class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
{
    // Санах ойн хадгалалт — Global User id буюу Guid түлхүүр болон T утга
    private readonly Dictionary<Guid, T> _store = new();

    /// <inheritdoc/>
    public void Add(T entity)
    {
        if (_store.ContainsKey(entity.Id))
            throw new InvalidOperationException($"Id {entity.Id}-тэй entity аль хэдийн байна.");

        _store[entity.Id] = entity;
    }

    /// <inheritdoc/>
    public T? GetById(Guid id) =>
        _store.TryGetValue(id, out var entity) ? entity : null;

    /// <inheritdoc/>
    public IReadOnlyList<T> GetAll() =>
        _store.Values.ToList().AsReadOnly();

    /// <inheritdoc/>
    public void Update(T entity)
    {
        if (!_store.ContainsKey(entity.Id))
            throw new KeyNotFoundException($"Id {entity.Id}-тэй entity олдсонгүй.");

        _store[entity.Id] = entity;
    }

    /// <inheritdoc/>
    public void Delete(Guid id) => _store.Remove(id);
}
