using EmlakPortali.Models;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Mapping;

public static class ViewModelMapper
{
    public static ListingModel ToModel(Listing listing) => new()
    {
        Id = listing.Id,
        Title = listing.Title,
        Description = listing.Description,
        City = listing.City,
        Price = listing.Price,
        CategoryId = listing.CategoryId,
        CategoryName = listing.Category?.Name,
        HasPhoto = listing.PhotoContentType != null
    };

    public static void Apply(ListingModel model, Listing listing)
    {
        listing.Title = model.Title;
        listing.Description = model.Description;
        listing.City = model.City;
        listing.Price = model.Price;
        listing.CategoryId = model.CategoryId;
    }

    public static CategoryModel ToModel(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name
    };
}
