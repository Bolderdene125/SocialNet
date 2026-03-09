using SocialNet.Core.Models;

namespace SocialNet.Core.Interfaces;

/// <summary>
/// Сэтгэгдлийн interface
/// Post, Reel, Story оос гадна Photo ч гэсэн энэ interface-г хэрэгжүүлж болно.
/// </summary>
public interface ICommentable
{
    /// <summary>
    /// Бүх сэтгэгдэл.
    /// Хуучнаас шинэ рүү эрэмбэлсэн байдлаар
    /// </summary>
    IReadOnlyList<Comment> Comments { get; }

    /// <summary>
    /// Шинэ сэтгэгдэл нэмэх.
    /// </summary>
    /// <param name="comment">Нэмэгдэх сэтгэгдлийн объект. Өмнө нь үүсгэсэн байх ёстой.</param>
    void AddComment(Comment comment);

    /// <summary>
    /// ID-аар сэтгэгдэл устгах.
    /// Зөвхөн сэтгэгдэл бичсэн хэрэглэгч эсвэл админ устгах эрхтэй
    /// </summary>
    /// <param name="commentId">Устгах сэтгэгдлийн ID.</param>
    void RemoveComment(Guid commentId);
}