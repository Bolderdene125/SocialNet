using SocialNet.Core.Enums;
using SocialNet.Core.Models;

namespace SocialNet.Core.Interfaces;

/// <summary>
/// Нийтлэлтэй холбоотой business logic interface.
/// </summary>
public interface IPostService
{
    /// <summary>Шинэ post үүсгэх.</summary>
    Post CreatePost(Guid authorId, string content, Visibility visibility = Visibility.Public);

    /// <summary>Reaction дарах</summary>
    void ReactToPost(Guid postId, Guid userId, ReactionType type);

    /// <summary>Ссэтгэгдэл бичих.</summary>
    Comment CommentOnPost(Guid postId, Guid authorId, string text);

    /// <summary>Хуваалцах.</summary>
    void SharePost(Guid postId, Guid userId);

    /// <summary>Нэг хэрэглэгчийн бүх нийтлэлийг шинээс нь эхлэн буцаана.</summary>
    IReadOnlyList<Post> GetPostsByUser(Guid userId);

    /// <summary>
    /// Feed буюу дагаж буй хүмүүсийн нийтлэлүүд,
    /// шинээс эхлэн эрэмблэгдсэн байдалтай гарна
    /// </summary>
    IReadOnlyList<Post> GetFeed(Guid userId);

    /// <summary>Нийтлэл устгах — зөвхөн нийтлэгч өөрөө устгах боломжтой.</summary>
    void DeletePost(Guid postId, Guid requestingUserId);
}
