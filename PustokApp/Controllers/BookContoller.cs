using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Models.Data;

namespace PustokApp.Controllers
{
    public class BookContoller : Controller
    {
        private readonly PustokAppDb _context;
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Detail(int? id)
        {
            if (id is null)
                return NotFound();
            
            var book = _context.book
                .Include(a => a.author)
                .Include(g => g.genre)
                .Include(im => im.bookImages)
                .FirstOrDefault(b=>b.Id == id);
                ;
            if(book == null) 
                return NotFound();
                
            return View(book);

        }


    }
}
