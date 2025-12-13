// Guestbook/Controllers/AdminController.cs

using Guestbook.Data;
using Guestbook.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http; // Required for Session

namespace Guestbook.Controllers
{
    public class AdminController : Controller
    {
        private readonly GuestbookContext _context;
        // Your secret code for the admin page
        private const string AdminCode = "6767";

        public AdminController(GuestbookContext context)
        {
            _context = context;
        }

        // --- Helper to check access on all protected actions ---
        private IActionResult CheckAccess()
        {
            // Check if the session variable "IsAdmin" is set to "true"
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                // Store an error message for the login page
                TempData["AccessError"] = "Access Denied. Please enter the administrator code.";
                return RedirectToAction("AdminLogin");
            }
            return null; // Access granted
        }


        // 1. LOGIN PAGE (GET)
        public IActionResult AdminLogin()
        {
            // If they are already logged in, redirect them to the index
            if (HttpContext.Session.GetString("IsAdmin") == "true")
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        // 2. LOGIN PROCESSING (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminLogin(string adminCode)
        {
            if (adminCode == AdminCode)
            {
                // Set a session variable to grant access
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Index"); // Send them to the main admin page
            }

            // Code was incorrect
            TempData["Error"] = "Invalid administrator code.";
            return View();
        }

        // Optional: Logout Action
        public IActionResult AdminLogout()
        {
            HttpContext.Session.Clear(); // Clears all session data
            return RedirectToAction("Index", "Comments"); // Redirect to the main guestbook
        }


        // 3. ADMIN INDEX - THE LIST OF ALL COMMENTS (Protected)
        public async Task<IActionResult> Index()
        {
            // Check if the user is authorized before proceeding
            var accessCheck = CheckAccess();
            if (accessCheck != null)
            {
                return accessCheck;
            }

            // If authorized, fetch all comments
            return View(await _context.Comment.ToListAsync());
        }


        // 4. DETAILS Action (Protected)
        public async Task<IActionResult> Details(int? id)
        {
            var accessCheck = CheckAccess();
            if (accessCheck != null) { return accessCheck; }

            if (id == null) return NotFound();

            var comment = await _context.Comment.FirstOrDefaultAsync(m => m.Id == id);
            if (comment == null) return NotFound();

            // Explicitly point to the Details view in the Comments folder
            return View("~/Views/Comments/Details.cshtml", comment);
        }

        // 5. EDIT Action (GET - Protected)
        public async Task<IActionResult> Edit(int? id)
        {
            var accessCheck = CheckAccess();
            if (accessCheck != null) { return accessCheck; }

            if (id == null) return NotFound();
            var comment = await _context.Comment.FindAsync(id);
            if (comment == null) return NotFound();

            // Explicitly point to the Edit view in the Comments folder
            return View("~/Views/Comments/Edit.cshtml", comment);
        }

        // 6. EDIT Action (POST - Protected)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Comment comment)
        {
            var accessCheck = CheckAccess();
            if (accessCheck != null) { return accessCheck; }

            if (id != comment.Id) return NotFound();

            // 1. Fetch the original comment from the database
            var commentToUpdate = await _context.Comment.FindAsync(id);

            if (commentToUpdate == null) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // 2. Use SetValues to only update the properties that were posted 
                    //    in the 'comment' object (Author, Email, Message),
                    //    leaving PostDate and any other fields untouched.
                    _context.Entry(commentToUpdate).CurrentValues.SetValues(comment);

                    // *** FIX: Explicitly set DatePosted and LikeNum to NOT be modified. ***
                    // This tells Entity Framework to ignore the '01/01/0001' default value 
                    // copied by SetValues and retain the original value from the database.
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
            // If model state is invalid, return to the edit view
            return View("~/Views/Comments/Edit.cshtml", comment);
        }

        // 7. DELETE Action (GET - Protected)
        public async Task<IActionResult> Delete(int? id)
        {
            var accessCheck = CheckAccess();
            if (accessCheck != null) { return accessCheck; }

            if (id == null) return NotFound();
            var comment = await _context.Comment.FirstOrDefaultAsync(m => m.Id == id);
            if (comment == null) return NotFound();

            // Explicitly point to the Delete view in the Comments folder
            return View("~/Views/Comments/Delete.cshtml", comment);
        }

        // 8. DELETE Action (POST - Protected)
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