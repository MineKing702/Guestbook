using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Guestbook.Models;

public class Comment
{
    public int Id { get; set; }
    public string? Email { get; set; }
    public string? Content { get; set; }
    public int LikeNum { get; set; }
    [Display(Name = "Date Posted")]
    [DataType(DataType.Date)]

    public DateTime DatePosted { get; set; }
}

