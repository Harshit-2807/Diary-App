using DiaryApp.Data;
using DiaryApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DiaryApp.Controllers;

public class DiaryEntriesController(ApplicationDbContext db) : Controller
{
    private void ValidateEntry(DiaryEntry entry)
    {
        if (entry.Title.Length is < 3 or > 100)
            ModelState.AddModelError("Title", "Title must be between 3 and 100 characters long!");
        else if (entry.Content.Length is < 10 or > 500)
            ModelState.AddModelError("Content", "Content must be between 10 and 500 characters long!");
        else if (entry.CreatedOn == DateTime.MinValue)
            ModelState.AddModelError("CreatedOn", "Please add a valid date to your day journal!");
    }

    public IActionResult Index()
    {
        List<DiaryEntry> entries = db.DiaryEntries.OrderByDescending(e => e.CreatedOn).ToList();
        return View(entries);
    }

    public IActionResult Create()
    {
        return View("Upsert", new DiaryEntry());
    }

    [HttpPost]
    public IActionResult Create(DiaryEntry entry)
    {
        ValidateEntry(entry);
        if (!ModelState.IsValid) return View("Upsert", entry);

        db.DiaryEntries.Add(entry); // Add the entry to the database
        db.SaveChanges(); // Save the changes
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        DiaryEntry? entry = db.DiaryEntries.Find(id);
        if (entry == null) return NotFound();
        return View("Upsert", entry);
    }

    [HttpPost]
    public IActionResult Edit(DiaryEntry entry)
    {
        ValidateEntry(entry);
        if (!ModelState.IsValid) return View("Upsert", entry);

        db.DiaryEntries.Update(entry); // Update the entry in the database
        db.SaveChanges(); // Save the changes
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var entry = db.DiaryEntries.Find(id);
        if (entry == null) return NotFound();
        db.DiaryEntries.Remove(entry);
        db.SaveChanges();
        return RedirectToAction("Index");
    }
}