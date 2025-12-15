

using GitHubPortfolioAPI;
using GitHubService;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<GitHubOptions>(builder.Configuration.GetSection("GitHub"));

builder.Services.AddMemoryCache();

builder.Services.AddTransient<IGitHubClientService>(sp =>
{
    var options = sp.GetRequiredService<IOptions<GitHubOptions>>().Value;
    return new GitHubClientService(options.Token);
});

builder.Services.Decorate<IGitHubClientService, GitHubClientServiceCacheDecorator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.Run();
