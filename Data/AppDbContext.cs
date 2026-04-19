using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore_EF.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore_EF.Data
{
    public class AppDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.\\SQLEXPRESS;Database=BookStore_EF;Trusted_Connection=True;TrustServerCertificate = true");
        }
        DbSet<Author> authors {  get; set; }
        DbSet<Book> books { get; set; }
        DbSet<Category> categories { get; set; }    

    }
}
