using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Models;
using PustokApp.Models.Data;
using PustokApp.Models.ViewModels;

namespace PustokApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly PustokAppDb _context;

        public HomeController(PustokAppDb context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            Homevm vm = new Homevm()
            {
                slides = _context.slide.ToList(),
                books = _context.book
                .Include(p => p.author)
                .
                ToList(),
            };
            return View(vm);
        }

        
    }
}
