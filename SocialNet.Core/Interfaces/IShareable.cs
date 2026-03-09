namespace SocialNet.Core.Interfaces;

/// <summary>
/// (share/repost) болох контентын interface.
/// </summary>
public interface IShareable
{
    /// <summary>контент хэдэн удаа share хийгдсэн тоо.</summary>
    int ShareCount { get; }

    /// <summary>
    /// Нэг хэрэглэгч нэг удаа л тооцогдоно — давтан share хийвэл тоо өсөхгүй.
    /// </summary>
    /// <param name="userId">Дамжуулж буй хэрэглэгчийн ID.</param>
    void Share(Guid userId);
}
