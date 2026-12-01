using Microsoft.EntityFrameworkCore;
using NotesApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotesApp.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Note> Notes { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public static string DbPath { get; } = System.IO.Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Storage", "notes.db"
        );
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(DbPath)!);
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
            optionsBuilder.LogTo(Console.WriteLine);
        }
    }
}
