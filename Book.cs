using System;
using System.Collections.Generic;
using System.Text;

namespace Library
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public int PageCount { get; set; }

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="author"> books author </param>
        /// <param name="title"> title of book </param>
        /// <param name="price"> books price </param>
        /// <param name="pageCount"> books number of pages </param>
        public Book(string author, string title, double price, int pageCount)
        {
            Author = author;
            Title = title;
            Price = price;
            PageCount = pageCount;
        }
    }
}
