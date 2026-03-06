// DTOs/FootballApi/MatchDto.cs
using System.Text.Json.Serialization;

namespace SoccerNewsFeed.DTOs.FootballApi;

public record MatchDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("utcDate")] DateTimeOffset UtcDate,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("homeTeam")] TeamDto HomeTeam,
    [property: JsonPropertyName("awayTeam")] TeamDto AwayTeam,
    [property: JsonPropertyName("score")] ScoreDto Score
);

public record TeamDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string Name
);

public record ScoreDto(
    [property: JsonPropertyName("fullTime")] FullTimeDto FullTime
);

public record FullTimeDto(
    [property: JsonPropertyName("home")] int? Home,
    [property: JsonPropertyName("away")] int? Away
);

public record MatchesResponseDto(
    [property: JsonPropertyName("matches")] List<MatchDto> Matches
);