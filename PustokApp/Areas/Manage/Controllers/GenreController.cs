using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PustokApp.Models;
using PustokApp.Models.Data;

namespace PustokApp.Areas.Manage.Controllers;
[Area("Manage")]

    public class GenreController
        (PustokAppDb _context)
        : Controller
{
    public IActionResult Index()
    {
        var genres = _context.genre.ToList();
        return View(genres);
    }


    public IActionResult Create()
    {
        
        return View();
    }
    [HttpPost]
    public IActionResult Create(Genre genre)
    {
        if (string.IsNullOrWhiteSpace(genre.Name))
            return BadRequest();

       if (_context.genre.Any(x => x.Name.ToLower() == genre.Name.ToLower()))
            return BadRequest();

       _context.genre.Add(genre);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}

