using SocialNet.Core.Enums;
using SocialNet.Core.Interfaces;

namespace SocialNet.Core.Models;

/// <summary>
/// Бүх нийтлэлийн төрөл буюу текст, зураг, story, reel гэх мэт суурь класс.
/// Post той холбоотой бүх үйлдлээ энд тодорхойлсон.
/// "BasePost" гэдэг нь хийсвэр ойлголт бөгөөд өөрөө пост үүсгэх гэж байгаа гэсэн үг биш.
/// Мөн үргэлж тодорхой төрлийн пост хэрэгтэй (жишээ нь: Post, Story). 
/// Түүнчлэн abstract болгосноор BasePost-оос шууд instance үүсгэхээс сэргийлж өгч байгаа.
///
/// Хэрэгжүүлсэн interface-үүд:
///   IReactable   — reaction хүлээн авна
///   ICommentable — сэтгэгдэл хүлээн авна
///   IShareable   — share хийх боломжтой
/// </summary>
public abstract class BasePost : BaseEntity, IReactable, ICommentable, IShareable
{
    // ─── Үндсэн мэдээлэл ─────────────────────────────────────────────────────

    /// <summary>Нийтлэгчийн ID. Пост үүсэхэд л тогтоогдох ба дараа өөрчлөгдөхгүй.</summary>
    public required Guid AuthorId { get; init; }

    /// <summary>Нийтлэлийг хэн үзэж болохыг тодорхойлсон ба анхдагч утга нь Public байна.</summary>
    public Visibility Visibility { get; set; } = Visibility.Public;

    // --- IReactable ---

    private readonly Dictionary<Guid, ReactionType> _reactions = new();

    /// <inheritdoc/>
    public void AddReaction(Guid userId, ReactionType type)
    {
        // Dictionary key байгаа эсэхийг шалгахгүй ба байвал солиж, байхгүй бол нэмнэ
        _reactions[userId] = type;
        MarkUpdated();  // UpdatedAt-г шинэчлэнэ
    }

    /// <inheritdoc/>
    public void RemoveReaction(Guid userId)
    {
        if (_reactions.Remove(userId))  // Remove хийгдсэн эсэхийг шалгаад
            MarkUpdated();              // амжилттай бол цагийг нь шинэчлэх
    }

    /// <inheritdoc/>
    public int TotalReactions => _reactions.Count;

    /// <summary>
    /// Бүх reaction ы read-only харагдац.
    /// Гаднаас харж болох ч өөрчлөх боломжгүй.
    /// </summary>
    public IReadOnlyDictionary<Guid, ReactionType> Reactions => _reactions;

    // --- ICommentable ---

    private readonly List<Comment> _comments = new();

    /// <inheritdoc/>
    public IReadOnlyList<Comment> Comments => _comments.AsReadOnly();

    /// <inheritdoc/>
    public void AddComment(Comment comment)
    {
        ArgumentNullException.ThrowIfNull(comment);  // null утга ирвэл шууд алдаа заана
        _comments.Add(comment);
        MarkUpdated();
    }

    /// <inheritdoc/>
    public void RemoveComment(Guid commentId)
    {
        int removed = _comments.RemoveAll(c => c.Id == commentId);
        if (removed > 0)
            MarkUpdated();
    }

    // --- IShareable ---

    private readonly List<Guid> _sharedByUserIds = new();

    /// <inheritdoc/>
    public int ShareCount => _sharedByUserIds.Count;

    /// <inheritdoc/>
    public void Share(Guid userId)
    {
        // Нэг хэрэглэгч нэг л удаа тооцогдоно — дахин share хийсэн ч тоо нэмэгдэхгүй
        if (!_sharedByUserIds.Contains(userId))
        {
            _sharedByUserIds.Add(userId);
            MarkUpdated();
        }
    }

    // --- Polymorphism -----

    /// <summary>
    /// Abstract метод — дэд класс бүр өөрийн агуулгыг товч тайлбарлана.
    /// Post класс текстээ харуулна, Story класс media URL харуулна гэх мэтээр...
    /// </summary>
    public abstract string GetContentSummary();

    public override string ToString() =>
        $"[{GetType().Name}] {GetContentSummary()} | " +
        $"❤️ {TotalReactions}  💬 {Comments.Count}  🔁 {ShareCount}";
}

// =======================================================

/// <summary>
/// Энгийн текст нийтлэл. Facebook дээрх шиг.
/// </summary>
public class Post : BasePost
{
    /// <summary>Нийтлэлийн текст — гол агуулга.</summary>
    public required string Content { get; set; }

    /// <summary>Зураг хавсаргасан бол URL авах ба одоохондоо хоосон ч байж болно.</summary>
    public List<string> ImageUrls { get; set; } = new();

    /// <inheritdoc/>
    public override string GetContentSummary()
    {
        if (string.IsNullOrEmpty(Content))
            return "[Хоосон пост]";

        // Урт нийтлэлийн эхний 60 тэмдэгтийг л харуулна, үлдсэн нь "…" тэмдэгээр илэрхийлэгдэнэ.
        string preview = Content.Length > 60
            ? Content[..60] + "…"
            : Content;

        return $"\"{preview}\"";
    }
}

// =======================================================

/// <summary>
/// Story пост — 24 цагийн дараа автоматаар алга болно.
/// Instagram/Snapchat-ийн story-той адил.
/// </summary>
public class Story : BasePost
{
    /// <summary>Зураг эсвэл видеоны URL.</summary>
    public required string MediaUrl { get; set; }

    /// <summary>Хэзээ дуусгавар болох. Үүсэх үедээ UTC.Now + 24 цаг гэж тооцогдоно.</summary>
    public DateTime ExpiresAt { get; init; } = DateTime.UtcNow.AddHours(24);

    /// <summary>Дууссан эсэх. Одоогийн цаг ExpiresAt-аас хэтэрсэн эсэхээс хамаарна.</summary>
    public bool IsExpired => DateTime.UtcNow > ExpiresAt;

    /// <inheritdoc/>
    public override string GetContentSummary()
    {
        if (IsExpired)
            return "[Дууссан story]";

        // Товчхон харуулах
        string shortUrl = MediaUrl.Length > 30
            ? MediaUrl[..30] + "…"
            : MediaUrl;

        return $"[Story] {shortUrl}";
    }
}