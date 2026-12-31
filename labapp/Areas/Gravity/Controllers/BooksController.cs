using labapp.Gravity.Data;
using labapp.Gravity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace labapp.Areas.Gravity.Controllers;

[Area("Gravity")]
[Authorize]
public class BooksController(GravityContext context) : Controller
{
    private readonly GravityContext _context = context;

    // GET: /Gravity/Books?page=1&pageSize=20
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Books.AsNoTracking();
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0 && page > totalPages) page = totalPages;

        var books = await query
            .Include(b => b.Publisher)
            .OrderByDescending(b => b.BookId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalCount = totalCount;

        return View(books);
    }

    // GET: /Gravity/Books/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.LanguageId = new SelectList(
            await _context.BookLanguages.OrderBy(l => l.LanguageName).ToListAsync(),
            "LanguageId", "LanguageName");
        return View();
    }

    // POST: /Gravity/Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (book.PublisherId is int pid && !await _context.Publishers.AnyAsync(p => p.PublisherId == pid))
            ModelState.AddModelError(nameof(Book.PublisherId), "Wybrany wydawca nie istnieje.");

        if (!ModelState.IsValid)
        {
            ViewBag.PublisherName = await _context.Publishers
                .Where(p => p.PublisherId == book.PublisherId)
                .Select(p => p.PublisherName)
                .FirstOrDefaultAsync();
            ViewBag.LanguageId = new SelectList(
                await _context.BookLanguages.OrderBy(l => l.LanguageName).ToListAsync(),
                "LanguageId", "LanguageName", book.LanguageId);
            return View(book);
        }

        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Dodano książkę „{book.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Gravity/Books/Edit/1
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null) return NotFound();

        ViewBag.PublisherName = await _context.Publishers
            .Where(p => p.PublisherId == book.PublisherId)
            .Select(p => p.PublisherName)
            .FirstOrDefaultAsync();
        ViewBag.LanguageId = new SelectList(
            await _context.BookLanguages.OrderBy(l => l.LanguageName).ToListAsync(),
            "LanguageId", "LanguageName", book.LanguageId);
        return View(book);
    }

    // POST: /Gravity/Books/Edit/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.BookId) return NotFound();

        if (book.PublisherId is int pid && !await _context.Publishers.AnyAsync(p => p.PublisherId == pid))
            ModelState.AddModelError(nameof(Book.PublisherId), "Wybrany wydawca nie istnieje.");

        if (!ModelState.IsValid)
        {
            ViewBag.PublisherName = await _context.Publishers
                .Where(p => p.PublisherId == book.PublisherId)
                .Select(p => p.PublisherName)
                .FirstOrDefaultAsync();
            ViewBag.LanguageId = new SelectList(
                await _context.BookLanguages.OrderBy(l => l.LanguageName).ToListAsync(),
                "LanguageId", "LanguageName", book.LanguageId);
            return View(book);
        }

        _context.Update(book);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Zaktualizowano książkę „{book.Title}”.";
        return RedirectToAction(nameof(Edit), new { id = book.BookId });
    }
}