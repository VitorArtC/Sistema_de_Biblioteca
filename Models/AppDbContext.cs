using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data de Livros
        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Title = "Dom Casmurro",
                Author = "Machado de Assis",
                Genre = "Romance Clássico",
                Year = 1899,
                ISBN = "9788508151516",
                Description = "Dom Casmurro é uma das grandes obras-primas da literatura brasileira. Escrito por Machado de Assis, o romance aborda as memórias de Bento Santiago (o Bentinho) e sua conturbada relação com Capitu, levantando a eterna dúvida literária: Capitu traiu ou não Bentinho com seu melhor amigo, Escobar?",
                CoverUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?auto=format&fit=crop&q=80&w=600",
                IsBorrowed = false
            },
            new Book
            {
                Id = 2,
                Title = "O Alquimista",
                Author = "Paulo Coelho",
                Genre = "Ficção/Filosofia",
                Year = 1988,
                ISBN = "9788575427583",
                Description = "O Alquimista conta a história do jovem pastor espanhol Santiago, que viaja de sua terra natal rumo ao Egito em busca de um tesouro escondido perto das Pirâmides. Uma jornada repleta de mistério, sabedoria e autodescoberta.",
                CoverUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?auto=format&fit=crop&q=80&w=600",
                IsBorrowed = false
            },
            new Book
            {
                Id = 3,
                Title = "O Pequeno Príncipe",
                Author = "Antoine de Saint-Exupéry",
                Genre = "Fábula / Literatura Infantil",
                Year = 1943,
                ISBN = "9788522031436",
                Description = "Um piloto de avião cai no deserto do Saara e encontra um pequeno rapaz com cabelos de ouro que diz vir de outro planeta. Uma história profunda e poética sobre amizade, amor e a essência da vida humana.",
                CoverUrl = "https://images.unsplash.com/photo-1476275466078-4007374efbbe?auto=format&fit=crop&q=80&w=600",
                IsBorrowed = false
            },
            new Book
            {
                Id = 4,
                Title = "1984",
                Author = "George Orwell",
                Genre = "Distopia",
                Year = 1949,
                ISBN = "9788535914849",
                Description = "Uma das obras mais marcantes do século XX. O romance projeta uma sociedade totalitária controlada pelo 'Grande Irmão' (Big Brother), onde a vigilância é constante, a individualidade é proibida e a própria verdade é manipulada pelo governo.",
                CoverUrl = "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?auto=format&fit=crop&q=80&w=600",
                IsBorrowed = false
            }
        );

        // Seed data de Usuários para testes
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Email = "admin@biblioteca.com",
                Password = "admin", // Senha simples para fins de teste conforme solicitado
                FullName = "Administrador do Sistema",
                Role = "Admin"
            },
            new User
            {
                Id = 2,
                Email = "user@biblioteca.com",
                Password = "user",
                FullName = "Usuário Comum",
                Role = "User"
            }
        );
    }
}
