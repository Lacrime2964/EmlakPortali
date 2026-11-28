using EmlakPortali.Mapping;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers;

[Authorize]
public class ListingController : Controller
{
    private readonly GenericRepository<Listing> _listings;
    private readonly GenericRepository<Category> _categories;

    public ListingController(GenericRepository<Listing> listings, GenericRepository<Category> categories)
    {
        _listings = listings;
        _categories = categories;
    }

    public async Task<IActionResult> Index()
    {
        await LoadCategoriesAsync();
        return View(await GetListingsAsync(null));
    }

    public async Task<IActionResult> ListAjax(int? categoryId)
    {
        return PartialView("_ListingRows", await GetListingsAsync(categoryId));
    }

    public async Task<IActionResult> Photo(int id)
    {
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        var photo = await _listings.Query().Where(listing => listing.Id == id)
            .Select(listing => new { listing.Photo, listing.PhotoContentType })
            .SingleOrDefaultAsync();

        return photo?.Photo is null || photo.PhotoContentType is null
            ? NotFound()
            : File(photo.Photo, photo.PhotoContentType);
    }

    public async Task<IActionResult> Add()
    {
        await LoadCategoriesAsync();
        return View("Form", new ListingModel());
    }

    [HttpPost]
    public async Task<IActionResult> Add(ListingModel model)
    {
        model.Id = 0;
        await ValidateCategoryAsync(model);
        var listing = new Listing();
        await ApplyPhotoAsync(model, listing);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View("Form", model);
        }

        ViewModelMapper.Apply(model, listing);
        await _listings.AddAsync(listing);
        TempData["Success"] = "İlan eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var listing = await _listings.GetByIdAsync(id);
        if (listing is null)
            return NotFound();

        await LoadCategoriesAsync();
        return View("Form", ViewModelMapper.ToModel(listing));
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, ListingModel model)
    {
        var listing = await _listings.GetByIdAsync(id);
        if (listing is null)
            return NotFound();

        model.Id = id;
        model.HasPhoto = listing.PhotoContentType != null;
        await ValidateCategoryAsync(model);
        await ApplyPhotoAsync(model, listing);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View("Form", model);
        }

        ViewModelMapper.Apply(model, listing);
        await _listings.UpdateAsync();
        TempData["Success"] = "İlan güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var listing = await _listings.GetByIdAsync(id);
        if (listing is null)
            return NotFound();

        await _listings.DeleteAsync(listing);
        TempData["Success"] = "İlan silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<ListingModel>> GetListingsAsync(int? categoryId)
    {
        var query = _listings.Query()
            .Where(listing => categoryId == null || listing.CategoryId == categoryId);
        return await query.OrderByDescending(listing => listing.Id).Select(listing => new ListingModel
        {
            Id = listing.Id,
            Title = listing.Title,
            City = listing.City,
            Price = listing.Price,
            CategoryName = listing.Category.Name,
            HasPhoto = listing.PhotoContentType != null
        }).ToListAsync();
    }

    private async Task ApplyPhotoAsync(ListingModel model, Listing listing)
    {
        if (!ModelState.IsValid)
            return;

        if (model.PhotoFile is null)
        {
            if (model.RemovePhoto)
            {
                listing.Photo = null;
                listing.PhotoContentType = null;
            }

            return;
        }

        if (model.PhotoFile.Length == 0 || model.PhotoFile.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError(nameof(model.PhotoFile), "En fazla 5 MB boyutunda bir fotoğraf seçin.");
            return;
        }

        using var stream = new MemoryStream();
        await model.PhotoFile.CopyToAsync(stream, HttpContext.RequestAborted);
        var bytes = stream.ToArray();
        string? contentType = null;
        if (bytes.AsSpan().StartsWith(new byte[] { 0xff, 0xd8, 0xff }))
            contentType = "image/jpeg";
        else if (bytes.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a }))
            contentType = "image/png";

        if (contentType is null)
        {
            ModelState.AddModelError(nameof(model.PhotoFile), "JPG veya PNG biçiminde fotoğraf seçin.");
            return;
        }

        listing.Photo = bytes;
        listing.PhotoContentType = contentType;
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await _categories.Query().OrderBy(category => category.Name).ToListAsync();
        ViewBag.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name));
    }

    private async Task ValidateCategoryAsync(ListingModel model)
    {
        if (ModelState.IsValid && !await _categories.Query().AnyAsync(category => category.Id == model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Seçilen kategori bulunamadı.");
    }
}
