using CadastroUsuario.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CadastroUsuario.Infrastructure.Db;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Role).HasConversion<string>();
        });
    }
}