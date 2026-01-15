using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using GuestBook._2._0.Models;

namespace GuestBook._2._0.Data
{
    public class GuestbookContext : DbContext
    {
        public GuestbookContext(DbContextOptions<GuestbookContext> options)
            : base(options)
        {
        }

        public DbSet<GuestbookEntry> GuestbookEntries { get; set; }
    }
}