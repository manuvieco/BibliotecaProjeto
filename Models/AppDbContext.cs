using Microsoft.EntityFrameworkCore;
using BibliotecaProjeto.Models;

namespace BibliotecaProjeto.Models;

public class AppDbContext : DbContext
{
    public DbSet<Livro> Livros { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=biblioteca.db");
    }
}