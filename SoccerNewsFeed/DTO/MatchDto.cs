
using System.Text.Json.Serialization;

namespace SoccerNewsFeed.DTOs.FootballApi;

public abstract record MatchDto(
    int Id,
    DateTimeOffset UtcDate,
    string Status,
    TeamDto HomeTeam,
    TeamDto AwayTeam,
    ScoreDto Score
);

public abstract record TeamDto(int Id, string Name);

public abstract record ScoreDto(FullTimeDto FullTime);

public abstract record FullTimeDto(int? Home, int? Away);

public record MatchesResponseDto(List<MatchDto> Matches);