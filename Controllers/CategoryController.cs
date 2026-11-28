using EmlakPortali.Mapping;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers;

[Authorize]
public class CategoryController : Controller
{
    private readonly GenericRepository<Category> _categories;
    private readonly GenericRepository<Listing> _listings;

    public CategoryController(GenericRepository<Category> categories, GenericRepository<Listing> listings)
    {
        _categories = categories;
        _listings = listings;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categories.Query().OrderBy(category => category.Name).ToListAsync();
        return View(categories.Select(ViewModelMapper.ToModel).ToList());
    }

    public IActionResult Add() => View("Form", new CategoryModel());

    [HttpPost]
    public async Task<IActionResult> Add(CategoryModel model)
    {
        model.Id = 0;
        if (!ModelState.IsValid)
            return View("Form", model);

        await _categories.AddAsync(new Category { Name = model.Name });
        TempData["Success"] = "Kategori eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        return category is null ? NotFound() : View("Form", ViewModelMapper.ToModel(category));
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, CategoryModel model)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category is null)
            return NotFound();

        model.Id = id;
        if (!ModelState.IsValid)
            return View("Form", model);

        category.Name = model.Name;
        await _categories.UpdateAsync();
        TempData["Success"] = "Kategori güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category is null)
            return NotFound();

        if (await _listings.Query().AnyAsync(listing => listing.CategoryId == id))
        {
            TempData["Error"] = "İlanı olan kategori silinemez.";
            return RedirectToAction(nameof(Index));
        }

        await _categories.DeleteAsync(category);
        TempData["Success"] = "Kategori silindi.";
        return RedirectToAction(nameof(Index));
    }
}
