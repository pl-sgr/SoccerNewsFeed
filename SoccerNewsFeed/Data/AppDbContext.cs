using Microsoft.EntityFrameworkCore;
using SoccerNewsFeed.Models;

namespace SoccerNewsFeed.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Post> Posts => Set<Post>();
}