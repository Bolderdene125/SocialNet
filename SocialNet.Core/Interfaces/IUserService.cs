using SocialNet.Core.Models;

namespace SocialNet.Core.Interfaces;

/// <summary>
/// Хэрэглэгчтэй холбоотой бизнесийн логикийн interface.
///
/// Program.cs эсвэл Controller нь Repository-тэй биш, зөвхөн Service-тэй харилцана.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Шинэ хэрэглэгч бүртгэх.
    /// Хэрэв username давхцвал алдаа шиднэ.
    /// </summary>
    User Register(string username, string email, string fullName, byte age);

    /// <summary>Нэрээр хэрэглэгч хайх. Олдохгүй бол null буцаана.</summary>
    User? FindByUsername(string username);

    /// <summary>Нэг хэрэглэгч нөгөө хэрэглэгчээ дагах.</summary>
    void Follow(Guid followerId, Guid targetId);

    /// <summary>Хүлээгдэж буй follow хүсэлтийг зөвшөөрөх.</summary>
    void AcceptFollow(Guid followerId, Guid targetId);

    /// <summary>хэрэглэгч нь хэдэн хүн дагаж байгааг буцаана.</summary>
    IReadOnlyList<User> GetFollowing(Guid userId);

    /// <summary>хэрэглэгчийг хэдэн хүн дагаж байгааг буцаана.</summary>
    IReadOnlyList<User> GetFollowers(Guid userId);
}
