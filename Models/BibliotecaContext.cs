using Microsoft.EntityFrameworkCore;

namespace BibliotecaProjeto.Models;

public class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
        : base(options)
    {
    }

    public DbSet<Livro> Livros { get; set; }
}