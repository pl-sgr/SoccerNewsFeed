// Models/Post.cs

using System.ComponentModel.DataAnnotations;

namespace SoccerNewsFeed.Models;

public class Post
{
    public int Id { get; init; }
    [StringLength(100), Required] public required string Title { get; init; }
    [StringLength(300), Required] public required string Content { get; init; }
    public DateTimeOffset DateCreated { get; init; }
    public DateTimeOffset? DateModified { get; init; }
}