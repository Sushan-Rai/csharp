using Microsoft.EntityFrameworkCore;
using BookApi.Data;
using BookApi.Services;
using BookApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Services (Dependency Injection)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Configure SQLite
builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseSqlite("Data Source=books.db"));

// 3. Register Repository
builder.Services.AddScoped<IBookRepository, BookRepository>();

var app = builder.Build();

// 4. Configure HTTP Pipeline (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Ensure Database is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    db.Database.EnsureCreated();
}

app.Run();