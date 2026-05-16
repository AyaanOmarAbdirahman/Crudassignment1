using Microsoft.EntityFrameworkCore;
using ASPCRUDAssignment.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }
public DbSet<Order> orders {get; set;}
}