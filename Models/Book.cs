using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore_EF.Models
{
    public class Book
    {
        // each book has a title
        // , ISBN number, price, number of pages, the year
        public int Id { get; set; }
        public int ISBN { get; set; }
       
        public string? Title { get; set; }
        public decimal Price { get; set; }
        public int NumberofPages { get; set; }
        public DateTime Year { get; set; }
        bool InStock { get; set; }
    }
}
