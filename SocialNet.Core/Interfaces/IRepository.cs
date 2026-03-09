namespace SocialNet.Core.Interfaces;

/// <summary>
/// Аливаа T төрлийн entity-г хадгалах Repository interface.
///
/// Repository Pattern нь өгөгдөл хаана хадгалагддагийг
/// Service давхаргаас нууж өгнө.
/// Service нь зөвхөн энэ interface-тэй харилцана — хадгалалтын дэлгэрэнгүйг мэдэх шаардлагагүй.
/// </summary>
/// <typeparam name="T">Хадгалагдах entity-н төрөл (IIdentifiable хэрэгжүүлсэн байх ёстой).</typeparam>
public interface IRepository<T> where T : IIdentifiable
{
    /// <summary>Шинэ entity хадгалах.</summary>
    void Add(T entity);

    /// <summary>ID-аар entity хайх. Олдохгүй бол null буцаана.</summary>
    T? GetById(Guid id);

    /// <summary>Хадгалагдсан бүх entity-г буцаана.</summary>
    IReadOnlyList<T> GetAll();

    /// <summary>Байгаа entity-г шинэчлэх (Id-аар тааруулан орлуулна).</summary>
    void Update(T entity);

    /// <summary>ID-аар entity устгана.</summary>
    void Delete(Guid id);
}
