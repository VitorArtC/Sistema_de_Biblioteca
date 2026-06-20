using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
    [Display(Name = "Título")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome do autor deve ter no máximo 100 caracteres.")]
    [Display(Name = "Autor")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "O gênero é obrigatório.")]
    [StringLength(50, ErrorMessage = "O gênero deve ter no máximo 50 caracteres.")]
    [Display(Name = "Gênero")]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ano de publicação é obrigatório.")]
    [Range(1, 2100, ErrorMessage = "Por favor, insira um ano válido.")]
    [Display(Name = "Ano de Publicação")]
    public int Year { get; set; }

    [Required(ErrorMessage = "O ISBN é obrigatório.")]
    [RegularExpression(@"^(97(8|9))?\d{9}(\d|X)$", ErrorMessage = "Formato de ISBN inválido (deve ter 10 ou 13 dígitos).")]
    [Display(Name = "ISBN")]
    public string ISBN { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição/sinopse é obrigatória.")]
    [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres.")]
    [Display(Name = "Descrição")]
    public string Description { get; set; } = string.Empty;

    [Url(ErrorMessage = "Por favor, insira uma URL de imagem válida.")]
    [Display(Name = "URL da Capa do Livro")]
    public string CoverUrl { get; set; } = string.Empty;

    // Propriedades de empréstimo
    public bool IsBorrowed { get; set; } = false;
    
    [Display(Name = "Data de Empréstimo")]
    public DateTime? BorrowedDate { get; set; }
    
    [Display(Name = "Data de Devolução")]
    public DateTime? DueDate { get; set; }

    public int DaysRemaining => DueDate.HasValue ? (DueDate.Value.Date - DateTime.Today).Days : 0;
}

