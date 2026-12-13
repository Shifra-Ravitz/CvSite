using Cvsite.Services.Options;
using Cvsite.Services.Interfaces;
using Cvsite.Services.Services;
using CvSite.Api.Decorators;
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.Configure<GitHubOptions>(
    builder.Configuration.GetSection("GitHub"));
builder.Services.AddControllers();
builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.AddMemoryCache();
builder.Services.Decorate<IGitHubService, CachedGitHubService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
