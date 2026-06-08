using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

// ============================================================================
// PARTE 1: CLASSES DE DOMÍNIO (Modelos)
// ============================================================================
public class Autor
{
    public int AutorId { get; set; }
    public string Nome { get; set; }

    // Propriedade de navegação (Associação 1 para Muitos)
    public ICollection<Livro> Livros { get; set; } = new List<Livro>();
}

public class Livro
{
    public int LivroId { get; set; }
    public string Titulo { get; set; }
    public int AnoPublicacao { get; set; }

    // Chave estrangeira e propriedade de navegação
    public int AutorId { get; set; }
    public Autor Autor { get; set; }
}

// ============================================================================
// PARTE 2: CONTEXTO DO BANCO DE DADOS (Entity Framework)
// ============================================================================
public class BibliotecaContext : DbContext
{
    public DbSet<Autor> Autores { get; set; }
    public DbSet<Livro> Livros { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Cria um banco de dados local SQLite chamado biblioteca.db
        optionsBuilder.UseSqlite("Data Source=biblioteca.db");
    }
}

// ============================================================================
// PARTE 3: PROGRAMA PRINCIPAL E CONSULTAS LINQ
// ============================================================================
public class Program
{
    public static void Main()
    {
        using (var context = new BibliotecaContext())
        {
            // Garante que o banco de dados seja criado na primeira execução
            context.Database.EnsureCreated();

            // Alimenta o banco se ele estiver vazio (Seed)
            if (!context.Autores.Any())
            {
                var autor1 = new Autor { Nome = "Machado de Assis" };
                var autor2 = new Autor { Nome = "Clarice Lispector" };

                context.Autores.AddRange(autor1, autor2);
                context.Livros.AddRange(
                    new Livro { Titulo = "Dom Casmurro", AnoPublicacao = 1899, Autor = autor1 },
                    new Livro { Titulo = "Memórias Póstumas", AnoPublicacao = 1881, Autor = autor1 },
                    new Livro { Titulo = "A Hora da Estrela", AnoPublicacao = 1977, Autor = autor2 },
                    new Livro { Titulo = "Laços de Família", AnoPublicacao = 1960, Autor = autor2 },
                    new Livro { Titulo = "Água Viva", AnoPublicacao = 1973, Autor = autor2 }
                );
                context.SaveChanges();
            }

            Console.WriteLine("--- SISTEMA BIBLIOTECÁRIO ---\n");

            // CONSULTA 1: Dados de duas classes relacionadas (Include/Join)
            Console.WriteLine("1. Livros e seus respectivos autores:");
            var consultaDuasClasses = context.Livros
                .Include(l => l.Autor)
                .Select(l => new { l.Titulo, NomeAutor = l.Autor.Nome })
                .ToList();

            foreach (var item in consultaDuasClasses)
            {
                Console.WriteLine($"- '{item.Titulo}' escrito por {item.NomeAutor}");
            }

            // CONSULTA 2: Funções de grupo (Count)
            Console.WriteLine("\n2. Quantidade de livros por Autor:");
            var consultaGrupo = context.Livros
                .GroupBy(l => l.Autor.Nome)
                .Select(g => new { Autor = g.Key, TotalLivros = g.Count() })
                .ToList();

            foreach (var item in consultaGrupo)
            {
                Console.WriteLine($"- {item.Autor} possui {item.TotalLivros} livro(s).");
            }

            // CONSULTA 3: Filtro principal (WHERE) e filtro do grupo (HAVING)
            Console.WriteLine("\n3. Autores com mais de 1 livro publicado após 1900:");
            var consultaWhereHaving = context.Livros
                .Where(l => l.AnoPublicacao > 1900) // Filtro principal (WHERE)
                .GroupBy(l => l.Autor.Nome)         // Agrupamento
                .Where(g => g.Count() > 1)          // Filtro de grupo (HAVING)
                .Select(g => new { Autor = g.Key, Quantidade = g.Count() })
                .ToList();

            foreach (var item in consultaWhereHaving)
            {
                Console.WriteLine($"- {item.Autor} ({item.Quantidade} livros após 1900)");
            }
        }

        Console.ReadLine(); // Mantém a janela aberta após a execução
    }
}