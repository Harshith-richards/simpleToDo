using Microsoft.EntityFrameworkCore;
using SimpleTodo.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services to the dependency injection container.
builder.Services.AddControllersWithViews();

// Register the EF Core DbContext and connect to SQL Server Express.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TodoItems}/{action=Index}/{id?}");

app.Run();
