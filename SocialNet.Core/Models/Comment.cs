using SocialNet.Core.Enums;
using SocialNet.Core.Interfaces;

namespace SocialNet.Core.Models;

/// <summary>
/// Comment нь өөрөө ч reaction хүлээн авах боломжтой (IReactable).
/// ParentCommentId байвал энэ нь хариу сэтгэгдэл мөн.
/// </summary>
public class Comment : BaseEntity, IReactable
{
    // --- Үндсэн мэдээлэл ---

    /// <summary>Сэтгэгдэл бичсэн хэрэглэгчийн ID.</summary>
    public required Guid AuthorId { get; init; }

    /// <summary>Сэтгэгдлийн текст агуулга.</summary>
    public required string Text { get; set; }

    /// <summary>
    /// Хариу сэтгэгдэл байвал эх сэтгэгдлийн ID.
    /// null бол нийтлэл дээрх шууд сэтгэгдэл.
    /// </summary>
    public Guid? ParentCommentId { get; init; }

    // --- IReactable хэрэгжүүлэлт ---

    /*
     * Dictionary<Guid, ReactionType>:
     *   Түлхүүр = userId (нэг хэрэглэгч нэг л reaction үлдээнэ)
     *   Утга    = сонгосон reaction төрөл
     * Энэ бүтэц нь давхардлыг автоматаар хориглоно.
     */
    private readonly Dictionary<Guid, ReactionType> _reactions = new();

    /// <inheritdoc/>
    public void AddReaction(Guid userId, ReactionType type)
    {
        // Аль хэдийн reaction үлдээсэн бол шинэчилнэ, үгүй бол нэмнэ
        _reactions[userId] = type;
    }

    /// <inheritdoc/>
    public void RemoveReaction(Guid userId) => _reactions.Remove(userId);

    /// <inheritdoc/>
    public int TotalReactions => _reactions.Count;

    /// <summary>Сэтгэгдэл дээрх бүх reaction-ы read-only харагдац.</summary>
    public IReadOnlyDictionary<Guid, ReactionType> Reactions => _reactions;

    public override string ToString() =>
        $"  💬 \"{Text}\" ({TotalReactions} reaction)";
}
