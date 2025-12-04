using Microsoft.EntityFrameworkCore;
using ToDoList.Models;

namespace ToDoList.Data;

public class ToDoDbContext : DbContext
{
    public ToDoDbContext(DbContextOptions<ToDoDbContext> options) : base(options) { }

    public DbSet<ToDoItem> ToDoItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ToDoItem>(eb =>
        {
            eb.HasKey(x => x.Id);
            eb.Property(x => x.Title).IsRequired().HasMaxLength(500);
            eb.Property(x => x.CreatedAt).IsRequired();
        });
    }
}
