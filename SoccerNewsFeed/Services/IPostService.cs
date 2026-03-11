using SoccerNewsFeed.DTO;


namespace  SoccerNewsFeed.Service;

public interface IPostService
{
    Task<PostDto> CreatePostAsync(string title, string content);
    Task<List<PostDto>> GetAllPostsAsync();
    
}