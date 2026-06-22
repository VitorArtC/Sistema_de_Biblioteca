using System.Collections.Generic;

namespace Biblioteca.Models;

public interface IBookRepository
{
    IEnumerable<Book> GetAll();
    Book? GetById(int id);
    void Add(Book book);
    IEnumerable<Book> Search(string query);
    void BorrowBook(int id);
    void ReturnBook(int id);
    IEnumerable<Book> GetBorrowed();
    void Update(Book book);
    void Delete(int id);
}

