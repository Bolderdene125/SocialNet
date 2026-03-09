using SocialNet.Core.Interfaces;

namespace SocialNet.Core.Models;

/// <summary>
/// Системийн бүх entity-н суурь abstract класс.
/// Давтагдашгүй ID болон цагийг автоматаар тохируулна.
///
/// ЯАГААД ABSTRACT: "BaseEntity" гэсэн объект нь өөрөө утгагүй
/// Abstract болгосноор хоосон суурь класс шууд үүсгэхийг хориглоно.
/// </summary>
public abstract class BaseEntity : IIdentifiable
{
    /// <summary>
    /// Давтагдашгүй танигч — объект үүсэх үед автоматаар тохируулагдана.
    /// 'init' гэдэг нь зөвхөн үүсгэх үед л тогтоогдох ба дараа өөрчлөгдөхгүй гэсэн утгатай.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Үүссэн цаг. Автоматаар тохируулагдах ба хэзээ ч өөрчлөгдөхгүй.</summary>
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    /// <summary>Хамгийн сүүлд шинэчлэгдсэн цаг.</summary>
    public DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;

    /// <summary>
    /// Аливаа өгөгдөл өөрчлөгдсөн бол дотроосоо дуудна.
    /// UpdatedAt-г тэр үеийн цаг руу нь шинэчилнэ.
    /// </summary>
    protected void MarkUpdated() => UpdatedAt = DateTime.UtcNow;
}
