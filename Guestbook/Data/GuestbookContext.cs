using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Guestbook.Models;

namespace Guestbook.Data
{
    public class GuestbookContext : DbContext
    {
        public GuestbookContext (DbContextOptions<GuestbookContext> options)
            : base(options)
        {
        }

        public DbSet<Guestbook.Models.Comment> Comment { get; set; } = default!;
    }
}
