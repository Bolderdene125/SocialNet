//SocialNet.App — нь SocialNet.Core номын санг тестлэх зориулалттай Console UI

using SocialNet.Core.Enums;
using SocialNet.Core.Models;
using SocialNet.Core.Repositories;
using SocialNet.Core.Services;
using System.Text;

// Крилл үсэг танихгүй байсан учир System.Text тэй хамт доорх мөр кодыг оруулсан.
Console.OutputEncoding = System.Text.Encoding.UTF8;

var userRepo = new InMemoryRepository<User>();
var postRepo = new InMemoryRepository<Post>();
var friendshipRepo = new InMemoryRepository<Friendship>();

var userService = new UserService(userRepo, friendshipRepo);
var postService = new PostService(postRepo, userRepo);

// Үр дүнгүүдээ тусгаарлаж харагдуулахын тулд уг функцийг нэмсэн.
void PrintSection(string title)
{
    Console.WriteLine();
    Console.WriteLine(new string('=', 60));
    Console.WriteLine($"  {title}");
    Console.WriteLine(new string('=', 60));
}

// 1. TEST USER үүд үүсгэсэн:
PrintSection("1. CREATING USERS");

var bold = userService.Register("bold_99", "bold@mail.com", "Болд Дорж", age: 24);
var saran = userService.Register("saran_mn", "saran@mail.com", "Сарантуяа Б.", age: 22);
var gana = userService.Register("gana007", "gana@mail.com", "Ганбаяр Т.", age: 30);

// Хэрэглэгчиддээ хувийн мэдээлэл нэмж өгсөн.
bold.Bio = "Mountain biker, Coffee addict";
saran.Bio = "Designer | Art & Tech";

Console.WriteLine($"Created: {bold}");
Console.WriteLine($"Created: {saran}");
Console.WriteLine($"Created: {gana}");


// 2. FOLLOW/FOLLOWERS:
PrintSection("2. FOLLOWING PEOPLE");

// Bold Sarantuyaa болон Ganbayar ийг дагана.
userService.Follow(bold.Id, saran.Id);
userService.Follow(bold.Id, gana.Id);
// Sarantuyaa Bold ыг буцааж дагасан.
userService.Follow(saran.Id, bold.Id);

Console.WriteLine($"Bold is following: {string.Join(", ", userService.GetFollowing(bold.Id).Select(u => u.Username))}");
Console.WriteLine($"Bold's followers: {string.Join(", ", userService.GetFollowers(bold.Id).Select(u => u.Username))}");

// Өөрийгөө дагах оролдлого хийвэл алдаа буцаана
try
{
    userService.Follow(bold.Id, bold.Id);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Expected error: {ex.Message}");
}


// 3. CREATE SOME POSTS:
PrintSection("3. CREATING POSTS");

var post1 = postService.CreatePost(
    bold.Id,
    "Just did 30km on my bike! Bogd mountain was amazing today.",
    Visibility.Public);

var post2 = postService.CreatePost(
    saran.Id,
    "C# 13 is out - some really cool new features. Threading just got better!",
    Visibility.Public);

var post3 = postService.CreatePost(
    gana.Id,
    "Personal note: Need to finish that report by April 5th.",
    Visibility.Private); // Зөвхөн Ganbayar энэ фостыг харж чадна. Private учраас

Console.WriteLine($"Bold's post: {post1}");
Console.WriteLine($"Sarantuyaa's post: {post2}");
Console.WriteLine($"Ganbayar's post: {post3} (private)");


// 4. ADD REACTIONS (LIKE, LOVE гэх зэрэг):
PrintSection("4. ADDING REACTIONS");

postService.ReactToPost(post1.Id, saran.Id, ReactionType.Love);
postService.ReactToPost(post1.Id, gana.Id, ReactionType.Wow);
postService.ReactToPost(post2.Id, bold.Id, ReactionType.Like);
postService.ReactToPost(post2.Id, gana.Id, ReactionType.Haha);  

// Хэрэглэгч нь дахиад reaction дарвал шинэчлэгдэнэ 
postService.ReactToPost(post1.Id, saran.Id, ReactionType.Like); // Sarantuyaa Love оос Like болсон

Console.WriteLine($"Bold's post has {post1.TotalReactions} reactions");
Console.WriteLine($"   Breakdown: {string.Join(", ", post1.Reactions.Select(r => r.Value))}");
Console.WriteLine($"Sarantuyaa's post has {post2.TotalReactions} reactions");


// 5. ADD COMMENTS:
PrintSection("5. ADDING COMMENTS");

var comment1 = postService.CommentOnPost(post1.Id, saran.Id, "It's crazy when you think about it");
var comment2 = postService.CommentOnPost(post1.Id, gana.Id, "I should try this Windows Programming Lesson !");
var comment3 = postService.CommentOnPost(post2.Id, bold.Id, "Thanks for sharing,it was really helpful for my studies !");

// Comment н дээр reaction дарсан
comment1.AddReaction(bold.Id, ReactionType.Like);
comment1.AddReaction(gana.Id, ReactionType.Love);

Console.WriteLine($"Bold's post has {post1.Comments.Count} comments:");
foreach (var c in post1.Comments)
    Console.WriteLine($"   {c}");

Console.WriteLine($"Sarantuyaa's post has {post2.Comments.Count} comments:");
foreach (var c in post2.Comments)
    Console.WriteLine($"   {c}");


// 6. SHARE POSTS:
PrintSection("6. SHARING POSTS");

postService.SharePost(post2.Id, bold.Id);  // Bold Sarantuyaa ын post-ийг share лсэн
postService.SharePost(post2.Id, gana.Id);  // Ganbayar бас share лсэн
postService.SharePost(post2.Id, bold.Id);  // Bold дахиж оролдсон ба тоо нь нэмэгдэхгүй

Console.WriteLine($"Sarantuyaa's post was shared {post2.ShareCount} times");


// 7. VIEW FEED (follow хийсэн хүмүүсийн постууд):
Console.WriteLine();
Console.WriteLine("--- Bold's feed (he follows Sarantuyaa and Ganbayar) ---");
var boldFeed = postService.GetFeed(bold.Id);
foreach (var p in boldFeed)
{
    var author = userRepo.GetById(p.AuthorId);
    Console.WriteLine($"   [@{author?.Username}] {p}");
}


// 8. DELETE A POST:
// Sarantuyaa Bold-ийн постыг устгах гэж оролдсон - амжилтгүй
try
{
    postService.DeletePost(post1.Id, saran.Id);
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine();
    Console.WriteLine($"Expected error: {ex.Message} (can't delete someone else's post)");
}

// Bold өөрийн постыг устгасан - амжилттай
postService.DeletePost(post1.Id, bold.Id);
Console.WriteLine($"Bold deleted his post. He now has {postService.GetPostsByUser(bold.Id).Count} posts");


// 9. SUMMARY:
PrintSection("9. SUMMARY");

Console.WriteLine($"Total users:  {userRepo.GetAll().Count}");
Console.WriteLine($"Total posts:  {postRepo.GetAll().Count}");
Console.WriteLine();
Console.WriteLine("Press any key to exit...");
Console.ReadKey();