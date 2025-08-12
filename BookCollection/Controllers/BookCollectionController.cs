using BookCollection.Data;
using BookCollection.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookCollection.Controllers;

public class BookCollectionController : Controller
{
    private readonly BookDbContext _dbContext;

    public BookCollectionController(BookDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IActionResult Index()
    {
        var books = _dbContext.Books.ToList();
        return View(books);
    }

    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (ModelState.IsValid)
        {
            if (book.CoverImage != null)
            {
                var fileName = Path.GetFileName(book.CoverImage.FileName);
                var extension = Path.GetExtension(fileName);
                if(extension == null || (extension != ".jpg" && extension != ".jpeg" && extension != ".png"))
                {
                    ModelState.AddModelError("CoverImage", "Only .jpg, .jpeg, and .png files are allowed.");
                    return View(book);
                }
                var currentDirectory = Directory.GetCurrentDirectory();
                var dir = new DirectoryInfo(Path.Combine(currentDirectory, "wwwroot", "images"));
                if (!dir.Exists)
                {
                    dir.Create();
                }
                var filePath = Path.Combine(currentDirectory, "wwwroot", "images", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await book.CoverImage.CopyToAsync(stream);
                }
                book.CoverImagePath = $"/images/{book.Id}.{book.Title}{extension}";
            }
            _dbContext.Books.Add(book);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(book);
    }

    [HttpGet]
    public IActionResult Edit(int? id)
    {
        var book = _dbContext.Books.Find(id);
        if (book == null)
        {
            return NotFound();
        }
        return View(book);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Book book)
    {
        if (ModelState.IsValid)
        {
            var existingBook = _dbContext.Books.Find(book.Id);
            if (existingBook == null)
            {
                return NotFound();
            }
            if (book.CoverImage != null)
            {
                var fileName = Path.GetFileName(book.CoverImage.FileName);
                var extension = Path.GetExtension(fileName);
                if(extension == null || (extension != ".jpg" && extension != ".jpeg" && extension != ".png"))
                {
                    ModelState.AddModelError("CoverImage", "Only .jpg, .jpeg, and .png files are allowed.");
                    return View(book);
                }
                var currentDirectory = Directory.GetCurrentDirectory();
                var dir = new DirectoryInfo(Path.Combine(currentDirectory, "wwwroot", "images"));
                if (!dir.Exists)
                {
                    dir.Create();
                }
                var filePath = Path.Combine(currentDirectory, "wwwroot", "images", fileName);
                // Delete the old cover image if it exists
                if (!string.IsNullOrEmpty(existingBook.CoverImagePath))
                {
                    var oldFilePath = Path.Combine(currentDirectory, "wwwroot", existingBook.CoverImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await book.CoverImage.CopyToAsync(stream);
                }
                existingBook.CoverImagePath = $"/images/{book.Id}.{book.Title}{extension}";
            }
            existingBook.Title = book.Title;
            existingBook.Description = book.Description;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.PublishedDate = book.PublishedDate;
            _dbContext.Books.Update(existingBook);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(book);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var book = _dbContext.Books.Find(id);
        if (book == null)
        {
            return NotFound();
        }
        if (!string.IsNullOrEmpty(book.CoverImagePath))
        {
            var currentDirectory = Directory.GetCurrentDirectory();
            var oldFilePath = Path.Combine(currentDirectory, "wwwroot", book.CoverImagePath.TrimStart('/'));
            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
        }
        _dbContext.Books.Remove(book);
        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


}
