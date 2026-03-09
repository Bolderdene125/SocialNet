using SocialNet.Core.Enums;

namespace SocialNet.Core.Interfaces;

/// <summary>
/// Reaction авах контентын interface (post, comment, story зэрэг).
/// Энэ interface-г хэрэгжүүлсэн дурын класс нь Like/Love/Haha зэрэг reaction уудыг дэмжинэ.
/// </summary>
public interface IReactable
{
    /// <summary>
    /// Reaction дарах эсвэл солих function.
    /// Нэг хэрэглэгч нэг удаа л reaction дуудаж болно — давтан дуудвал reaction нь шинэчлэгдэнэ.
    /// </summary>
    /// <param name="userId">Reaction дарж буй хэрэглэгчийн ID.</param>
    /// <param name="type">REaction төрөл (Like, Love, Haha, Wow, Sad, Angry).</param>
    void AddReaction(Guid userId, ReactionType type);

    /// <summary>Хэрэглэгчийн reaction устгах.</summary>
    /// <param name="userId">Reaction устгах хэрэглэгчийн ID.</param>
    void RemoveReaction(Guid userId);
    
    /// <summary>Бүх төрлийн reaction ы нийт тоо.</summary>
    int TotalReactions { get; }
}
