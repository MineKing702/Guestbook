using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Guestbook.Data;
using System;
using System.Linq;

namespace Guestbook.Models;

public class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new GuestbookContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<GuestbookContext>>()))
        {
            // Look for any Comments.
            if (context.Comment.Any())
            {
                return;   // DB has been seeded
            }
            context.Comment.AddRange(
                new Comment
                {
                    Email = "JohnDoe@gmail.com",
                    Name = "John Doe",
                    Content = "This is a great article! I learned a lot from it. Keep up the good work!",
                    LikeNum = 6,
                    DatePosted = DateTime.Parse("2024-7-17")
                },
                new Comment
                {
                    Email = "SmithJane@yahoo.com",
                    Name = "Jane Smith",
                    Content = "I have a question about one of the points you made. Could you elaborate more on....",
                    LikeNum = 7,
                    DatePosted = DateTime.Parse("2024-7-16")
                }
            );
            context.SaveChanges();
        }
    }
}
