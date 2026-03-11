using Microsoft.EntityFrameworkCore;
using SoccerNewsFeed.Data;
using SoccerNewsFeed.DTO;
using SoccerNewsFeed.DTO;
using SoccerNewsFeed.Models;
using SoccerNewsFeed.Service;

namespace SoccerNewsFeed.Services;

public class PostService(AppDbContext db) : IPostService
{
    public async Task<PostDto> CreatePostAsync(string title, string content)
    {
        var post = new Post
        {
            Title = title,
            Content = content,
            DateCreated = DateTimeOffset.UtcNow
        };

        try
        {
            db.Posts.Add(post);
            await db.SaveChangesAsync();

            return ToDto(post);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Post konnte nicht erstellt werden.", ex);
        }
    }

    public async Task<List<PostDto>> GetAllPostsAsync()
    {
        return await db.Posts
            .Select(p => ToDto(p))
            .ToListAsync();
    }

    private static PostDto ToDto(Post post) => new(
        Id: post.Id,
        Title: post.Title,
        Content: post.Content,
        DateCreated: post.DateCreated,
        DateModified: post.DateModified
    );
}