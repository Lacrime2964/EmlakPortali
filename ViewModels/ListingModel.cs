using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels;

public class ListingModel
{
    public int Id { get; set; }

    [Display(Name = "İlan başlığı")]
    [Required(ErrorMessage = "İlan başlığı zorunludur.")]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Açıklama")]
    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Şehir")]
    [Required(ErrorMessage = "Şehir zorunludur.")]
    [StringLength(80)]
    public string City { get; set; } = string.Empty;

    [Display(Name = "Fiyat (TL)")]
    [Range(typeof(decimal), "0.01", "9999999999999999.99", ErrorMessage = "Geçerli bir fiyat girin.")]
    public decimal Price { get; set; }

    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public bool HasPhoto { get; set; }

    public bool RemovePhoto { get; set; }

    [Display(Name = "Daire fotoğrafı")]
    public IFormFile? PhotoFile { get; set; }
}
