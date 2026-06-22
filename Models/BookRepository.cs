using System;
using System.Collections.Generic;
using System.Linq;

namespace Biblioteca.Models;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Book> GetAll()
    {
        return _context.Books.ToList();
    }

    public Book? GetById(int id)
    {
        return _context.Books.FirstOrDefault(b => b.Id == id);
    }

    public void Add(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.CoverUrl))
        {
            book.CoverUrl = "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?auto=format&fit=crop&q=80&w=600";
        }
        _context.Books.Add(book);
        _context.SaveChanges();
    }

    public IEnumerable<Book> Search(string query)
    {
        var availableBooks = _context.Books.Where(b => !b.IsBorrowed);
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

    public void BorrowBook(int id)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == id);
        if (book != null && !book.IsBorrowed)
        {
            book.IsBorrowed = true;
            book.BorrowedDate = DateTime.Now;
            book.DueDate = DateTime.Now.AddDays(14);
            _context.SaveChanges();
        }
    }

    public void ReturnBook(int id)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == id);
        if (book != null && book.IsBorrowed)
        {
            book.IsBorrowed = false;
            book.BorrowedDate = null;
            book.DueDate = null;
            _context.SaveChanges();
        }
    }

    public IEnumerable<Book> GetBorrowed()
    {
        return _context.Books.Where(b => b.IsBorrowed).ToList();
    }

    public void Update(Book book)
    {
        var existingBook = _context.Books.FirstOrDefault(b => b.Id == book.Id);
        if (existingBook != null)
        {
            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Genre = book.Genre;
            existingBook.Year = book.Year;
            existingBook.ISBN = book.ISBN;
            existingBook.Description = book.Description;
            
            if (!string.IsNullOrWhiteSpace(book.CoverUrl))
            {
                existingBook.CoverUrl = book.CoverUrl;
            }
            else
            {
                existingBook.CoverUrl = "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?auto=format&fit=crop&q=80&w=600";
            }

            // Preservar estado de empréstimo nas atualizações normais de CRUD
            existingBook.IsBorrowed = book.IsBorrowed;
            existingBook.BorrowedDate = book.BorrowedDate;
            existingBook.DueDate = book.DueDate;

            _context.SaveChanges();
        }
    }

    public void Delete(int id)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == id);
        if (book != null)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
        }
    }
}
