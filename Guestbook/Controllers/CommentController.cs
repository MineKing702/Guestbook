using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace Guestbook.Controllers
{
    public class CommentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
