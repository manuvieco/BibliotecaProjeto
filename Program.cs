using BibliotecaProjeto.Models;
using System.Linq;

using var db = new AppDbContext();

Console.WriteLine("=== SISTEMA BIBLIOTECA ===");

// CREATE
var livro = new Livro
{
    Titulo = "O Alquimista",
    Autor = "Paulo Coelho",
    Ano = 1988
};

db.Livros.Add(livro);
db.SaveChanges();

// READ
Console.WriteLine("\nLivros cadastrados:");

foreach (var l in db.Livros.ToList())
{
    Console.WriteLine($"{l.Id} - {l.Titulo} - {l.Autor}");
}