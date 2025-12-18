using Microsoft.EntityFrameworkCore;
using NotesWebApplication.Models;
using System;

namespace NotesWebApplication.Context
{
    public class NotesDbContext : DbContext
    {
        public NotesDbContext(DbContextOptions<NotesDbContext> options): base(options) { }

        public DbSet<NotesModel> Notes { get; set; }
    }
}
