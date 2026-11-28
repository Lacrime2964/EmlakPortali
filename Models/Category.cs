using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Models;

public class Category : BaseEntity
{
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
