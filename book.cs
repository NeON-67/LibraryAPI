
using System;
using Microsoft.EntityFrameworkCore;
using System.Linq;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author {get; set;} = string.Empty;

}

public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; } 
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=clean_v2.db");
}