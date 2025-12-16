using Guestbook.Data;
using Guestbook.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace Guestbook.Controllers
{
    public class AdminController : Controller
    {
        private readonly GuestbookContext _context;
        
        private const string AdminCode = "6767";

        public AdminController(GuestbookContext context)
        {
            _context = context;
        }

        private IActionResult CheckAccess()
        {
            // check if the user typed in the correct administrative code
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                // return an incorrect admin code error
                TempData["AccessError"] = "Access Denied. Please enter the administrator code.";
                return RedirectToAction("AdminLogin");
            }
            // sign in the user
            return null;
        }

        public IActionResult AdminLogin()
        {
            // check if user is already signed in as an admin
            if (HttpContext.Session.GetString("IsAdmin") == "true")
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminLogin(string adminCode)
        {
            if (adminCode == AdminCode)
            {
                // login the user and update the session to remember that
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Index");
            }

            // return an incorrect admin code error
            TempData["Error"] = "Invalid administrator code.";
            return View();
        }

        public IActionResult AdminLogout()
        {
            // clears the session data so the user must log in with the correct code again
            HttpContext.Session.Clear(); 
            // sends the user to the home page
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Index()
        {
            // check if the user is signed in as an admin
            var accessCheck = CheckAccess();
            if (accessCheck != null)
            {
                return accessCheck;
            }

            return View(await _context.Comment.ToListAsync());
        }

        // view details of a post
        public async Task<IActionResult> Details(int? id)
        {
            var accessCheck = CheckAccess();
            if (accessCheck != null) { return accessCheck; }

            if (id == null) return NotFound();

            var comment = await _context.Comment.FirstOrDefaultAsync(m => m.Id == id);
            if (comment == null) return NotFound();

            return View("~/Views/Comments/Details.cshtml", comment);
        }

        // edit a post
        public async Task<IActionResult> Edit(int? id)
        {
            var accessCheck = CheckAccess();
            if (accessCheck != null) { return accessCheck; }

            if (id == null) return NotFound();
            var comment = await _context.Comment.FindAsync(id);
            if (comment == null) return NotFound();

            return View("~/Views/Comments/Edit.cshtml", comment);
        }

        // save the edited changes to a post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Comment comment)
        {
            // check if the user is signed in as an admin
            var accessCheck = CheckAccess();
            if (accessCheck != null) { return accessCheck; }

            if (id != comment.Id) return NotFound();

            // grabs the original comment to save date posted and number of likes
            var commentToUpdate = await _context.Comment.FindAsync(id);

            if (commentToUpdate == null) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Entry(commentToUpdate).CurrentValues.SetValues(comment);
                    _context.Entry(commentToUpdate).Property(c => c.DatePosted).IsModified = false;
                    _context.Entry(commentToUpdate).Property(c => c.LikeNum).IsModified = false;

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Comment.Any(e => e.Id == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            
            return View("~/Views/Comments/Edit.cshtml", comment);
        }

        // Delete a post
        public async Task<IActionResult> Delete(int? id)
        {
            // check if the user is signed in as an admin
            var accessCheck = CheckAccess();
            if (accessCheck != null) { return accessCheck; }

            if (id == null) return NotFound();
            var comment = await _context.Comment.FirstOrDefaultAsync(m => m.Id == id);
            if (comment == null) return NotFound();

            return View("~/Views/Comments/Delete.cshtml", comment);
        }

        // Remove the post from the database
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var accessCheck = CheckAccess();
            if (accessCheck != null) { return accessCheck; }

            var comment = await _context.Comment.FindAsync(id);
            if (comment != null) _context.Comment.Remove(comment);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}