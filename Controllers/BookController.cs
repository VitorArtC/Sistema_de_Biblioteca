using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Biblioteca.Models;
using System;

namespace Biblioteca.Controllers;

[Authorize]
public class BookController : Controller
{
    private readonly IBookRepository _bookRepository;

    public BookController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    // GET: /Book
    [AllowAnonymous]
    public IActionResult Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var books = _bookRepository.Search(searchString);
        return View(books);
    }

    // GET: /Book/Details/5
    [AllowAnonymous]
    public IActionResult Details(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return NotFound();
        }
        return View(book);
    }

    // GET: /Book/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Book/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Create(Book book)
    {
        if (ModelState.IsValid)
        {
            _bookRepository.Add(book);
            TempData["SuccessMessage"] = "Livro cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        return View(book);
    }

    // GET: /Book/Borrowed
    public IActionResult Borrowed()
    {
        var borrowedBooks = _bookRepository.GetBorrowed();
        return View(borrowedBooks);
    }

    // GET: /Book/Borrow/5
    public IActionResult Borrow(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return NotFound();
        }

        if (book.IsBorrowed)
        {
            TempData["ErrorMessage"] = "Este livro já está emprestado!";
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(book);
    }

    // POST: /Book/Borrow/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Borrow(int id, int confirm)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return NotFound();
        }

        if (book.IsBorrowed)
        {
            TempData["ErrorMessage"] = "Este livro já está emprestado!";
            return RedirectToAction(nameof(Details), new { id });
        }

        _bookRepository.BorrowBook(id);
        TempData["SuccessMessage"] = $"Livro '{book.Title}' pego emprestado com sucesso!";
        return RedirectToAction(nameof(Borrowed));
    }

    // POST: /Book/Return/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Return(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return NotFound();
        }

        if (!book.IsBorrowed)
        {
            TempData["ErrorMessage"] = "Este livro não está emprestado!";
            return RedirectToAction(nameof(Index));
        }

        _bookRepository.ReturnBook(id);
        TempData["SuccessMessage"] = $"Livro '{book.Title}' devolvido com sucesso!";
        return RedirectToAction(nameof(Borrowed));
    }

    // GET: /Book/Edit/5
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return NotFound();
        }
        return View(book);
    }

    // POST: /Book/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(int id, Book book)
    {
        if (id != book.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _bookRepository.Update(book);
            TempData["SuccessMessage"] = "Livro atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        return View(book);
    }

    // POST: /Book/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return NotFound();
        }

        _bookRepository.Delete(id);
        TempData["SuccessMessage"] = "Livro excluído com sucesso!";
        return RedirectToAction(nameof(Index));
    }
}
