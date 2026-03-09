using SocialNet.Core.Enums;
using SocialNet.Core.Interfaces;
using SocialNet.Core.Models;

namespace SocialNet.Core.Services;

/// <summary>
/// Хэрэглэгчтэй холбоотой бизнесийн дүрмүүдийг хэрэгжүүлнэ.
/// Repository-тэй шууд биш, IRepository интерфэйсээр л харилцана.
/// Ингэснээр хадгалалтын арга солигдсон ч Service өөрчлөгдөхгүй
/// </summary>
public class UserService : IUserService
{

    private readonly IRepository<User>       _userRepo;
    private readonly IRepository<Friendship> _friendshipRepo;

    /// <summary>
    /// Constructor Injection — Service өөрөө Repository үүсгэхгүй, гаднаас хүлээж авна.
    /// Ингэснээр тест бичих болон Repository солиход хялбар болно.
    /// </summary>
    public UserService(IRepository<User> userRepo, IRepository<Friendship> friendshipRepo)
    {
        _userRepo       = userRepo;
        _friendshipRepo = friendshipRepo;
    }

    //  IUserService хэрэгжүүлэлт:

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">Нэр давхцсан тохиолдолд.</exception>
    public User Register(string username, string email, string fullName, byte age)
    {
        // ДҮРЭМ: нэрэвш давтагдашгүй байх ёстой
        if (_userRepo.GetAll().Any(u => u.Username == username.ToLower()))
            throw new InvalidOperationException($"'{username}' нэр аль хэдийн бүртгэгдсэн байна.");

        var user = new User
        {
            Username = username,
            Email    = email,
            FullName = fullName,
            Age      = age
        };

        _userRepo.Add(user);
        return user;
    }

    /// <inheritdoc/>
    public User? FindByUsername(string username) =>
        _userRepo.GetAll().FirstOrDefault(u => u.Username == username.ToLower());

    /// <inheritdoc/>
    /// <exception cref="ArgumentException">Өөрийгөө дагах оролдлого хийсэн тохиолдолд.</exception>
    public void Follow(Guid followerId, Guid targetId)
    {
        // ДҮРЭМ: өөрийгөө дагаж болохгүй
        if (followerId == targetId)
            throw new ArgumentException("Хэрэглэгч өөрийгөө дагаж болохгүй.");

        var follower = GetUserOrThrow(followerId);
        var target   = GetUserOrThrow(targetId);

        // ДҮРЭМ: давтан дагалт үүсгэхгүй
        bool alreadyFollowing = _friendshipRepo.GetAll()
            .Any(f => f.FollowerId == followerId && f.TargetId == targetId);

        if (alreadyFollowing) return;

        // Twitter/Instagram загвар шиг хүсэлтийг шууд зөвшөөрнө
        var friendship = new Friendship
        {
            FollowerId = followerId,
            TargetId   = targetId,
            Status     = FriendshipStatus.Pending
        };
        friendship.Accept();

        _friendshipRepo.Add(friendship);

        // Хоёр талын холбоог шинэчлэх
        follower.AddFollowing(targetId);
        target.AddFollower(followerId);
    }

    /// <inheritdoc/>
    public void AcceptFollow(Guid followerId, Guid targetId)
    {
        var friendship = _friendshipRepo.GetAll()
            .FirstOrDefault(f => f.FollowerId == followerId && f.TargetId == targetId)
            ?? throw new KeyNotFoundException("Дагалтын хүсэлт олдсонгүй.");

        friendship.Accept();
    }

    /// <inheritdoc/>
    public IReadOnlyList<User> GetFollowing(Guid userId)
    {
        var user = GetUserOrThrow(userId);
        return user.FollowingIds
            .Select(id => _userRepo.GetById(id))
            .Where(u => u is not null)
            .Cast<User>()
            .ToList()
            .AsReadOnly();
    }

    /// <inheritdoc/>
    public IReadOnlyList<User> GetFollowers(Guid userId)
    {
        var user = GetUserOrThrow(userId);
        return user.FollowerIds
            .Select(id => _userRepo.GetById(id))
            .Where(u => u is not null)
            .Cast<User>()
            .ToList()
            .AsReadOnly();
    }

    /// <summary>
    /// ID-аар хэрэглэгч олж буцаана. Олдохгүй бол тодорхой алдаа шиднэ.
    /// Null шалгах кодыг давтахаас зайлсхийхийн тулд энэ аргыг ашигласан (DRY зарчим).
    /// </summary>
    private User GetUserOrThrow(Guid id) =>
        _userRepo.GetById(id)
        ?? throw new KeyNotFoundException($"Id {id}-тэй хэрэглэгч олдсонгүй.");
}
