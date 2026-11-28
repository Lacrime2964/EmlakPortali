using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Models;

public class Listing : BaseEntity
{
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(80)]
    public string City { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public byte[]? Photo { get; set; }

    [MaxLength(20)]
    public string? PhotoContentType { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
