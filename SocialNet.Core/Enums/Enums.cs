namespace SocialNet.Core.Enums;

/// <summary>
/// Нийтлэл болон профайлын харагдах хүрээ.
/// </summary>
public enum Visibility
{
    /// <summary>Интернэтэд байгаа хэн ч үзэж болно</summary>
    Public,

    /// <summary>Зөвхөн найз/дагагчид нь үзнэ.</summary>
    FriendsOnly,

    /// <summary>Зөвхөн өөрөө үзнэ.</summary>
    Private
}

/// <summary>
/// Нийтлэл дээр үлдээж болох reaction төрлүүд.
/// Facebook-ийн reaction системтэй адилхан — Like дарсан ч дараа сольж болно.
/// </summary>
public enum ReactionType
{
    Like,
    Love,
    Haha,
    Wow,
    Sad,
    Angry
}

/// <summary>
/// Хоёр хэрэглэгчийн хоорондох харилцаа.
/// Follow хийсэн ч дараа нь блоклож болно.
/// </summary>
public enum FriendshipStatus
{
    /// <summary>Хүсэлт хүлээгдэж байгаа (зөвхөн private account тай үед)</summary>
    Pending,

    /// <summary>Хүсэлт зөвшөөрөгдсөн,бие биенийхээ постыг харж чадна гэсэн үг</summary>
    Accepted,

    /// <summary>
    /// Хаагдсан — хэрэглэгчийн контент харагдахгүй
    /// Блоклоход автоматаар follow цуцлагдана.
    /// </summary>
    Blocked
}