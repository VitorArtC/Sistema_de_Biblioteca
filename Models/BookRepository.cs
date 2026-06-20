using System;
using System.Collections.Generic;
using System.Linq;

namespace Biblioteca.Models;

public class BookRepository : IBookRepository
{
    private readonly List<Book> _books = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public BookRepository()
    {
        // Pre-populating the repository with some initial classic books
        Add(new Book
        {
            Title = "Dom Casmurro",
            Author = "Machado de Assis",
            Genre = "Romance Clássico",
            Year = 1899,
            ISBN = "9788508151516",
            Description = "Dom Casmurro é uma das grandes obras-primas da literatura brasileira. Escrito por Machado de Assis, o romance aborda as memórias de Bento Santiago (o Bentinho) e sua conturbada relação com Capitu, levantando a eterna dúvida literária: Capitu traiu ou não Bentinho com seu melhor amigo, Escobar?",
            CoverUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?auto=format&fit=crop&q=80&w=600"
        });

        Add(new Book
        {
            Title = "O Alquimista",
            Author = "Paulo Coelho",
            Genre = "Ficção/Filosofia",
            Year = 1988,
            ISBN = "9788575427583",
            Description = "O Alquimista conta a história do jovem pastor espanhol Santiago, que viaja de sua terra natal rumo ao Egito em busca de um tesouro escondido perto das Pirâmides. Uma jornada repleta de mistério, sabedoria e autodescoberta.",
            CoverUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?auto=format&fit=crop&q=80&w=600"
        });

        Add(new Book
        {
            Title = "O Pequeno Príncipe",
            Author = "Antoine de Saint-Exupéry",
            Genre = "Fábula / Literatura Infantil",
            Year = 1943,
            ISBN = "9788522031436",
            Description = "Um piloto de avião cai no deserto do Saara e encontra um pequeno rapaz com cabelos de ouro que diz vir de outro planeta. Uma história profunda e poética sobre amizade, amor e a essência da vida humana.",
            CoverUrl = "https://images.unsplash.com/photo-1476275466078-4007374efbbe?auto=format&fit=crop&q=80&w=600"
        });

        Add(new Book
        {
            Title = "1984",
            Author = "George Orwell",
            Genre = "Distopia",
            Year = 1949,
            ISBN = "9788535914849",
            Description = "Uma das obras mais marcantes do século XX. O romance projeta uma sociedade totalitária controlada pelo 'Grande Irmão' (Big Brother), onde a vigilância é constante, a individualidade é proibida e a própria verdade é manipulada pelo governo.",
            CoverUrl = "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?auto=format&fit=crop&q=80&w=600"
        });
    }

    public IEnumerable<Book> GetAll()
    {
        lock (_lock)
        {
            return _books.ToList();
        }
    }

    public Book? GetById(int id)
    {
        lock (_lock)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }
    }

    public void Add(Book book)
    {
        lock (_lock)
        {
            book.Id = _nextId++;
            // Se não houver URL de capa, atribuímos uma imagem padrão agradável baseada em livros
            if (string.IsNullOrWhiteSpace(book.CoverUrl))
            {
                book.CoverUrl = "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?auto=format&fit=crop&q=80&w=600";
            }
            _books.Add(book);
        }
    }

    public IEnumerable<Book> Search(string query)
    {
        lock (_lock)
        {
            var availableBooks = _books.Where(b => !b.IsBorrowed);
            if (string.IsNullOrWhiteSpace(query))
            {
                return availableBooks.ToList();
            }

            string lowerQuery = query.ToLower();
            return availableBooks.Where(b => 
                b.Title.ToLower().Contains(lowerQuery) || 
                b.Author.ToLower().Contains(lowerQuery) || 
                b.Genre.ToLower().Contains(lowerQuery) ||
                b.ISBN.Contains(lowerQuery)
            ).ToList();
        }
    }

    public void BorrowBook(int id)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null && !book.IsBorrowed)
            {
                book.IsBorrowed = true;
                book.BorrowedDate = DateTime.Now;
                book.DueDate = DateTime.Now.AddDays(14);
            }
        }
    }

    public void ReturnBook(int id)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null && book.IsBorrowed)
            {
                book.IsBorrowed = false;
                book.BorrowedDate = null;
                book.DueDate = null;
            }
        }
    }

    public IEnumerable<Book> GetBorrowed()
    {
        lock (_lock)
        {
            return _books.Where(b => b.IsBorrowed).ToList();
        }
    }
}

