using System.ComponentModel.DataAnnotations;

namespace SoccerNewsFeed.Models;

public class Player
{
    public int Id { get; init; }
    [StringLength(50), Required] public required string Name { get; init; }
    [StringLength(50), Required] public required string CurrentTeam { get; init; }
    public int Age { get; init; }
    public decimal MarketValue { get; init; }
    public int Season { get; init; }
}