using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using E_Ticaret.Data;
using E_Ticaret.Models;

namespace E_Ticaret.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Listeleme (GET: /Admin/Category)
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Id)
                .ToListAsync();

            return View(categories);
        }

        // 2. Yeni Kategori Formunu Açma (GET: /Admin/Category/Create)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 3. Yeni Kategoriyi Veritabanına Kaydetme (POST: /Admin/Category/Create)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            ModelState.Remove(nameof(Category.Products));

            if (string.IsNullOrWhiteSpace(model.Slug) && !string.IsNullOrWhiteSpace(model.Name))
            {
                model.Slug = GenerateSlug(model.Name);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Categories.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // 4. Kategori Düzenleme Formunu Açma (GET: /Admin/Category/Edit/5)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // 5. Kategori Güncelleme (POST: /Admin/Category/Edit/5)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            ModelState.Remove(nameof(Category.Products));

            if (string.IsNullOrWhiteSpace(model.Slug) && !string.IsNullOrWhiteSpace(model.Name))
            {
                model.Slug = GenerateSlug(model.Name);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // 6. Kategori Silme (POST: /Admin/Category/Delete/5)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Slug üretme işlemini tek yerde topladık ki Create ve Edit aynı kuralı kullansın
        private static string GenerateSlug(string text)
        {
            return text
                .Trim()
                .ToLowerInvariant()
                .Replace("ç", "c")
                .Replace("ğ", "g")
                .Replace("ı", "i")
                .Replace("ö", "o")
                .Replace("ş", "s")
                .Replace("ü", "u")
                .Replace(" ", "-");
        }
    }
}