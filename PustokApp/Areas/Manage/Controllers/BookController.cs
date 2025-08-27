using Microsoft.AspNetCore.Mvc;
using PustokApp.Models.Data;

namespace PustokApp.Areas.Manage.Controllers;
[Area("Manage")]
    public class BookController
        (PustokAppDb _context)
        : Controller
    {
        public IActionResult Index()
        {
         var books = _context.book.ToList();
            return View(books);
        }
    }

