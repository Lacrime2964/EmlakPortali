using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels;

public class CategoryModel
{
    public int Id { get; set; }

    [Display(Name = "Kategori adı")]
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;
}
