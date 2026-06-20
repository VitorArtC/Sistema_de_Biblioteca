using Microsoft.AspNetCore.Mvc;
using Biblioteca.Models;

namespace Biblioteca.Controllers;

public class BookController : Controller
{
    private readonly IBookRepository _bookRepository;

    public BookController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    // GET: /Book
    // GET: /Book?searchString=Machado
    public IActionResult Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var books = _bookRepository.Search(searchString);
        return View(books);
    }

    // GET: /Book/Details/5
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
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Book/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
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
    public IActionResult Borrow(int id, string matricula, string senha)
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

        // Validação mocada das credenciais
        if (matricula != "123456" || senha != "senha")
        {
            ViewBag.ErrorMessage = "Matrícula ou senha incorretas! (Dica: use Matrícula '123456' e Senha 'senha')";
            return View(book);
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
}

