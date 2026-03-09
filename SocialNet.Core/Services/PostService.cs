using SocialNet.Core.Enums;
using SocialNet.Core.Interfaces;
using SocialNet.Core.Models;

namespace SocialNet.Core.Services;

/// <summary>
/// Нийтлэлтэй холбоотой бизнесийн дүрмүүдийг хэрэгжүүлнэ.
/// "Зөвхөн нийтлэгч өөрөө устгана" гэх мэт дүрмүүдийг энд хэрэгжүүлж өгсөн.
/// </summary>
public class PostService : IPostService
{
    // --- Орж ирсэн хамаарлууд -------------------------------

    private readonly IRepository<Post> _postRepo;
    private readonly IRepository<User> _userRepo;

    /// <summary>
    /// PostService өөрөө Repository үүсгэхгүй, гаднаас хүлээж авна.
    /// </summary>
    public PostService(IRepository<Post> postRepo, IRepository<User> userRepo)
    {
        _postRepo = postRepo;
        _userRepo = userRepo;
    }

    //  IPostService хэрэгжүүлэлт :

    /// <inheritdoc/>
    public Post CreatePost(Guid authorId, string content, Visibility visibility = Visibility.Public)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Нийтлэлийн агуулга хоосон байж болохгүй.");

        var author = GetUserOrThrow(authorId);

        var post = new Post
        {
            AuthorId   = authorId,
            Content    = content,
            Visibility = visibility
        };

        _postRepo.Add(post);
        author.AddPostId(post.Id); // нийтлэлийн ID-г хэрэглэгчийн профайлтай холбоно

        return post;
    }

    /// <inheritdoc/>
    public void ReactToPost(Guid postId, Guid userId, ReactionType type)
    {
        var post = GetPostOrThrow(postId);
        GetUserOrThrow(userId); // хэрэглэгч байгаа эсэхийг шалгана
        post.AddReaction(userId, type);
    }

    /// <inheritdoc/>
    public Comment CommentOnPost(Guid postId, Guid authorId, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Comment текст хоосон байж болохгүй.");

        var post = GetPostOrThrow(postId);
        GetUserOrThrow(authorId);

        var comment = new Comment
        {
            AuthorId = authorId,
            Text     = text
        };

        post.AddComment(comment);
        return comment;
    }

    /// <inheritdoc/>
    public void SharePost(Guid postId, Guid userId)
    {
        var post = GetPostOrThrow(postId);
        GetUserOrThrow(userId);
        post.Share(userId);
    }

    /// <inheritdoc/>
    public IReadOnlyList<Post> GetPostsByUser(Guid userId)
    {
        return _postRepo.GetAll()
            .Where(p => p.AuthorId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToList()
            .AsReadOnly();
    }

    /// <inheritdoc/>
    public IReadOnlyList<Post> GetFeed(Guid userId)
    {
        var user = GetUserOrThrow(userId);

        // Feed = хэрэглэгч дагаж буй хүмүүсийн нийтлэл + өөрийнх
        var relevantUserIds = user.FollowingIds.Append(userId).ToHashSet();

        return _postRepo.GetAll()
            .Where(p => relevantUserIds.Contains(p.AuthorId)
                     && p.Visibility == Visibility.Public)
            .OrderByDescending(p => p.CreatedAt)
            .ToList()
            .AsReadOnly();
    }

    /// <inheritdoc/>
    /// <exception cref="UnauthorizedAccessException">Нийтлэгч бус хэн нэгэн устгах оролдлого хийсэн тохиолдолд.</exception>
    public void DeletePost(Guid postId, Guid requestingUserId)
    {
        var post   = GetPostOrThrow(postId);
        var author = GetUserOrThrow(requestingUserId);

        // ДҮРЭМ: зөвхөн нийтлэгч өөрөө устгаж чадна
        if (post.AuthorId != requestingUserId)
            throw new UnauthorizedAccessException("Зөвхөн нийтлэгч өөрийн нийтлэлийг устгаж чадна.");

        author.RemovePostId(postId);
        _postRepo.Delete(postId);
    }

    //  Дотоод туслах аргууд :

    private Post GetPostOrThrow(Guid id) =>
        _postRepo.GetById(id) ?? throw new KeyNotFoundException($"Id {id}-тэй нийтлэл олдсонгүй.");

    private User GetUserOrThrow(Guid id) =>
        _userRepo.GetById(id) ?? throw new KeyNotFoundException($"Id {id}-тэй хэрэглэгч олдсонгүй.");
}
