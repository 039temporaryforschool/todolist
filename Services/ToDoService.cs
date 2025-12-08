using Microsoft.EntityFrameworkCore;
using TodoList.Data;
using TodoList.Models;

namespace TodoList.Services;

public class ToDoService
{
    private readonly ToDoDbContext _db;

    public ToDoService(ToDoDbContext db)
    {
        _db = db;
    }

    public async Task<List<ToDoItem>> GetAllAsync()
    {
        return await _db.ToDoItems.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<ToDoItem?> GetAsync(Guid id)
    {
        return await _db.ToDoItems.FindAsync(id);
    }

    public async Task<ToDoItem> AddAsync(string title)
    {
        var item = new ToDoItem
        {
            Title = title,
            IsDone = false,
            // set CreatedAt to server local time to match display of creation time
            CreatedAt = DateTime.Now
            // OR use DateTime.UtcNow for UTC
        };

        _db.ToDoItems.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task ToggleAsync(Guid id)
    {
        var item = await _db.ToDoItems.FindAsync(id);
        if (item == null) return;
        item.IsDone = !item.IsDone;
        await _db.SaveChangesAsync();
    }

    public async Task RemoveAsync(Guid id)
    {
        var item = await _db.ToDoItems.FindAsync(id);
        if (item != null)
        {
            _db.ToDoItems.Remove(item);
            await _db.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(ToDoItem item)
    {
        _db.ToDoItems.Update(item);
        await _db.SaveChangesAsync();
    }
}
