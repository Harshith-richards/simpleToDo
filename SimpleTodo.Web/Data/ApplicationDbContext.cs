using Microsoft.EntityFrameworkCore;
using SimpleTodo.Web.Models;

namespace SimpleTodo.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<TodoItem> TodoItems => Set<TodoItem>();
}
