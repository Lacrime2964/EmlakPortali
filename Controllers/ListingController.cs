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
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View("Form", model);
        }

        var listing = new Listing();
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
        await ValidateCategoryAsync(model);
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
        var query = _listings.Query().Include(listing => listing.Category)
            .Where(listing => categoryId == null || listing.CategoryId == categoryId);
        var listings = await query.OrderByDescending(listing => listing.Id).ToListAsync();
        return listings.Select(ViewModelMapper.ToModel).ToList();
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
