using Microsoft.EntityFrameworkCore;
using SoccerNewsFeed.Components;
using SoccerNewsFeed.Data;
using SoccerNewsFeed.Service;
using SoccerNewsFeed.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPostService, PostService>();


builder.Services.AddHttpClient("FootballApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["FootballApi:BaseUrl"]!);
    client.DefaultRequestHeaders.Add("X-Auth-Token",
        builder.Configuration["FootballApi:ApiKey"]);
});
builder.Services.AddScoped<FootballApiService>(); 

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();