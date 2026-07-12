using BasicWebApiSample.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicWebApiSample.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.ToTable("TodoItems");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(100).IsRequired();
            entity.HasData(
                new TodoItem { Id = 1, Title = "完成 ASP.NET Core Web API 範例", IsCompleted = true },
                new TodoItem { Id = 2, Title = "建立 SQL Server 資料表", IsCompleted = true },
                new TodoItem { Id = 3, Title = "測試 GET /api/todos", IsCompleted = false },
                new TodoItem { Id = 4, Title = "測試 POST /api/todos", IsCompleted = false },
                new TodoItem { Id = 5, Title = "查看 Swagger API 文件", IsCompleted = false });
        });
    }
}
