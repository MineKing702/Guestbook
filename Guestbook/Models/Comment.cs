using System.ComponentModel.DataAnnotations;

namespace Guestbook.Models
{
    public class Comment
    {
        public string? Email { get; set; }
        public string? Content;
        public int LikeNum;
        public DateTime DatePosted;
    }
}
