using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Guestbook.Data;
using Guestbook.Models;
using Microsoft.AspNetCore.Http;

namespace Guestbook.Controllers
{
    public class CommentsController : Controller
    {
        private readonly GuestbookContext _context;

        public CommentsController(GuestbookContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Comment.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comment = await _context.Comment
                .FirstOrDefaultAsync(m => m.Id == id);
            if (comment == null)
            {
                return NotFound();
            }

            return View(comment);
        }

        public IActionResult Create()
        {
            return View();
        }

        // post comments
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Email,Content,Name")] Comment comment)
        {
            if (ModelState.IsValid)
            {
                comment.DatePosted = DateTime.Now;
                comment.LikeNum = 0;

                _context.Add(comment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(comment);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLike(int id)
        {
            var comment = await _context.Comment.FindAsync(id);

            if (comment == null)
            {
                return NotFound();
            }

            // --- Session Management for Like State ---
            // The liked comments IDs will be stored as a list of strings in the session.
            const string SessionKeyLikedComments = "LikedComments";

            // Get the current list of liked comment IDs from the session
            var likedComments = HttpContext.Session.GetString(SessionKeyLikedComments) != null
                ? HttpContext.Session.GetString(SessionKeyLikedComments).Split(',').ToList()
                : new List<string>();

            string commentIdString = id.ToString();

            // Check if the current comment is already liked by this session
            if (likedComments.Contains(commentIdString))
            {
                // UNLIKE: Remove the like
                comment.LikeNum--;
                likedComments.Remove(commentIdString);
            }
            else
            {
                // LIKE: Add a like
                comment.LikeNum++;
                likedComments.Add(commentIdString);
            }

            // Save the changes to the database
            try
            {
                _context.Update(comment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle concurrency issues if necessary
                return StatusCode(500, new { success = false, message = "Database error." });
            }

            // Update the session variable
            HttpContext.Session.SetString(SessionKeyLikedComments, string.Join(",", likedComments));

            // Return the new like count and the new state (liked or unliked)
            return Ok(new { success = true, newLikeNum = comment.LikeNum, isLiked = !likedComments.Contains(commentIdString) });
        }
    }
}
