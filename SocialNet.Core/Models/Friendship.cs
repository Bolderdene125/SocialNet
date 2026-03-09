using SocialNet.Core.Enums;

namespace SocialNet.Core.Models;

/// <summary>
/// Хоёр хэрэглэгчийн хоорондох дагалт/найзлалтын харилцаа.
/// FollowerId -> TargetId гэсэн чиглэлтэй байна.
/// </summary>
public class Friendship : BaseEntity
{
    /// <summary>Хүсэлт илгээсэн буюу дагасан хэрэглэгчийн ID.</summary>
    public required Guid FollowerId { get; init; }

    /// <summary>Дагагдаж буй хэрэглэгчийн ID.</summary>
    public required Guid TargetId { get; init; }

    /// <summary>Одоогийн төлөв.</summary>
    public FriendshipStatus Status { get; set; } = FriendshipStatus.Pending;

    /// <summary>Хүсэлт хүлээн авсан цаг. Хүлээгдэж байгаа бол null байна.</summary>
    public DateTime? AcceptedAt { get; private set; }

    /// <summary>Follow хүсэлт зөвшөөрч, хоорондын харилцааг нь идэвхжүүлэх.</summary>
    public void Accept()
    {
        Status     = FriendshipStatus.Accepted;
        AcceptedAt = DateTime.UtcNow;
    }

    /// <summary>Харилцааг нь хааж, контентыг нь харагдахгүй болгоно.</summary>
    public void Block() => Status = FriendshipStatus.Blocked;
}
