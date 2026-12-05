using Microsoft.EntityFrameworkCore;
using SortReviewApi.Data;
using SortReviewApi.Middleware;
using SortReviewApi.Options;
using SortReviewApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<RepoPathsOptions>(builder.Configuration.GetSection("RepoPaths"));

builder.Services.AddDbContext<SortReviewDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SortReviewDb")));

builder.Services.AddScoped<IRulesRepository, YamlRulesRepository>();
builder.Services.AddScoped<IFallbackLogImporter, FallbackLogCsvImporter>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SortReviewDbContext>();
    db.Database.Migrate();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Exposed so WebApplicationFactory<Program> works in the test project.
public partial class Program;
