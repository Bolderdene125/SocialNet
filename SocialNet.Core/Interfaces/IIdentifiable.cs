namespace SocialNet.Core.Interfaces;

/// <summary>
/// Системийн бүх объект (User, Post, Comment...) энэ interface г хэрэгжүүлэх ба
/// ингэснээр Repository өөр өөр төрлийн entity-г ижил аргаар хадгалах боломжтой болж байгаа
/// </summary>
public interface IIdentifiable
{
    /// <summary>
    /// Объект бүрийн давтагдашгүй identifier.
    /// Үүсэх мөчид нэг удаа тогтоогдох бөгөөд хэзээ ч өөрчлөгдөхгүй.
    /// </summary>
    Guid Id { get; }
}
