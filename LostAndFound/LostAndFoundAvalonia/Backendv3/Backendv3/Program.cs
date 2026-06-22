using Microsoft.EntityFrameworkCore;
using Server.EF_Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Context>(options =>
    options.UseSqlite("Data Source=lostfound.db"));

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ── Pipeline ─
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Context>();
    db.Database.EnsureCreated();

    // Neue Tabellen für n:m Tags nachrüsten, falls DB schon existiert
    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS Tags (
            Id   INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT    NOT NULL
        );
        CREATE TABLE IF NOT EXISTS ItemTag (
            ItemId INTEGER NOT NULL REFERENCES Items(Id) ON DELETE CASCADE,
            TagId  INTEGER NOT NULL REFERENCES Tags(Id)  ON DELETE CASCADE,
            PRIMARY KEY (ItemId, TagId)
        );
    ");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
