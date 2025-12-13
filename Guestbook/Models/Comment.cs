using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Guestbook.Models;

public class Comment
{
    public int Id { get; set; }


    [StringLength(60, MinimumLength = 3)]
    [EmailAddress]
    [Required]
    public string? Email { get; set; }


    [StringLength(25, MinimumLength = 1)]
    [Required]
    public string? Name { get; set; }


    [StringLength(100, MinimumLength = 1)]
    [Required]
    public string? Content { get; set; }


    [Display(Name = "Likes")]
    public int LikeNum { get; set; }


    [Display(Name = "Date Posted")]
    [DataType(DataType.Date)]
    public DateTime DatePosted { get; set; }
}

