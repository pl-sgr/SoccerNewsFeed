namespace SoccerNewsFeed.DTO;

public record PostDto(
    int Id,
    string Title,
    string Content,
    DateTimeOffset DateCreated,
    DateTimeOffset? DateModified
);