using SocialNet.Core.Enums;

namespace SocialNet.Core.Models;

/// <summary>
/// Сошиал сүлжээнд бүртгэлтэй хэрэглэгч.
/// BaseEntity-аас Id болон цаг тэмдэглэлийг удамшуулна.
/// </summary>
public class User : BaseEntity
{
    // --- Хувийн field-үүд -------------------------------

    private string _username = string.Empty;
    private string _email    = string.Empty;
    private byte   _age;

    // --- Заавал оруулах шинж чанарууд ------------------------

    /// <summary>
    /// Давтагдашгүй хэрэглэгчийн нэр (жишээ: @boldoo_99).
    /// Хоосон эсвэл зай агуулсан байвал алдаа шиднэ.
    /// Хадгалахдаа жижиг үсэг рүү хөрвүүлнэ.
    /// </summary>
    public required string Username
    {
        get => _username;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Хэрэглэгч нэр хоосон байж болохгүй.");

            _username = value.Trim().ToLower();
            MarkUpdated();
        }
    }

    /// <summary>
    /// Email хаяг.
    /// '@' тэмдэг агуулаагүй бол алдаа шиднэ.
    /// </summary>
    public required string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Цахим шуудангийн хаяг буруу байна.");

            _email = value.Trim().ToLower();
            MarkUpdated();
        }
    }

    /// <summary>Дэлгэцэн дэх бүтэн нэр (жишээ: "Болд Эрдэнэ").</summary>
    public required string FullName { get; set; }

    /// <summary>
    /// Хэрэглэгчийн нас.
    /// byte төрөл — нас 0–255 оос хэтрэхгүй
    /// 'init' — зөвхөн бүртгэх үед тогтоогдох ба дараа өөрчлөгдөхгүй.
    /// </summary>
    public byte Age
    {
        get => _age;
        init => _age = value;
    }

    // --- Нэмэлт профайл мэдээлэл -------------------------------

    /// <summary>Профайл хуудас дээр харагдах товч танилцуулга.</summary>
    public string Bio { get; set; } = string.Empty;

    /// <summary>Профайл зургийн URL хаяг.</summary>
    public string ProfilePictureUrl { get; set; } = string.Empty;

    /// <summary>Нийтлэлийн анхдагч харагдах байдал.</summary>
    public Visibility DefaultPostVisibility { get; set; } = Visibility.Public;

    // --- Хоорондын холбоо --------------------------------

    /*
     * Дотоод жагсаалтуудыг private байлгаж, зөвхөн internal аргаар
     * Service давхаргаас өөрчлүүлнэ. Гадаас шууд өөрчлөх боломжгүй.
     */
    private readonly List<Guid> _followingIds = new(); // хэрэглэгч дагаж буй хүмүүс
    private readonly List<Guid> _followerIds  = new(); // хэрэглэгчийг дагаж буй хүмүүс
    private readonly List<Guid> _postIds      = new(); // энэ хэрэглэгчийн нийтлэлийн ID-нууд

    /// <summary>Уг хэрэглэгч дагаж буй хүмүүсийн ID-нууд.</summary>
    public IReadOnlyList<Guid> FollowingIds => _followingIds.AsReadOnly();

    /// <summary>Хэрэглэгчийг дагагчдийн ID-нууд.</summary>
    public IReadOnlyList<Guid> FollowerIds  => _followerIds.AsReadOnly();

    /// <summary>Хэрэглэгчийн нийтлэлийн ID-нууд.</summary>
    public IReadOnlyList<Guid> PostIds      => _postIds.AsReadOnly();

    // --- Дотоод өөрчлөх аргууд (зөвхөн Service давхарга дуудна) -----------------

    /// <summary>Дагаж буй хүмүүсийн жагсаалтад нэмэх. Давхардалгүй.</summary>
    internal void AddFollowing(Guid userId) { if (!_followingIds.Contains(userId)) _followingIds.Add(userId); }

    /// <summary>Дагагчдийн жагсаалтад нэмэх. Давхардахгүйрээр.</summary>
    internal void AddFollower(Guid userId)  { if (!_followerIds.Contains(userId))  _followerIds.Add(userId);  }

    /// <summary>Нийтлэлийн ID-г профайлтай холбох.</summary>
    internal void AddPostId(Guid postId)    { if (!_postIds.Contains(postId))      _postIds.Add(postId);      }

    /// <summary>Нийтлэлийн ID-г профайлаас салгах.</summary>
    internal void RemovePostId(Guid postId) => _postIds.Remove(postId);

    /// <summary>Console.WriteLine()-д хэвлэгдэх хэлбэр.</summary>
    public override string ToString() =>
        $"@{Username} ({FullName}) | Нас: {Age} | " +
        $"Дагалт: {_followingIds.Count} | Дагагч: {_followerIds.Count}";
}
