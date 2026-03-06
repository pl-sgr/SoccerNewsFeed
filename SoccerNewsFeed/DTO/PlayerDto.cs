namespace SoccerNewsFeed.DTO;

public record PlayerDto(
    int Id,
    string Name,
    string CurrentTeam,
    int Age,
    decimal MarketValue
);