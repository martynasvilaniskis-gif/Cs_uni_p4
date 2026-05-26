using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.IO;

namespace Library
{
    class InOut
    {
        /// <summary>
        /// reads all books from file, returns all the books in a list
        /// </summary>
        /// <param name="CFd"> filename that will be read </param>
        /// <returns> all of the books from desired file </returns>
        public static List<Book> ReadBooks(string CFd)
        {
            List<Book> bookList = new List<Book>();

            using(StreamReader sr = new StreamReader(CFd, Encoding.UTF8))
            {
                sr.ReadLine();
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] lineParts = line.Split(';');
                    string author = lineParts[0];
                    string title = lineParts[1];
                    double price = Convert.ToDouble(lineParts[2]);
                    int pageCount = Convert.ToInt32(lineParts[3]);
                    Book book = new Book(author, title, price, pageCount);
                    bookList.Add(book);

                }
            }
            return bookList;
        }


        /// <summary>
        /// Prints all the books into Results.txt file
        /// </summary>
        /// <param name="Cfr"> file in which everything will be printed </param>
        /// <param name="books"> list of books </param>
        /// <param name="header"> header of file </param>
        public static void PrintBooks(string Cfr, List<Book> books, string header)
        {
            string line = new string('=', 55);

            using(var file = new StreamWriter(File.Open(Cfr, FileMode.Append), Encoding.UTF8))
            {
                if (books.Count > 0)
                {
                    file.WriteLine(header);
                    file.WriteLine(line);
                    file.WriteLine($"|\tAuthor\t|\tTitle\t|\tPrice\t|\tPages");
                    file.WriteLine(line);

                    for (int i = 0; i < books.Count; i++)
                    {
                        file.WriteLine($"|\t{books[i].Author}\t|\t{books[i].Title}\t|\t{books[i].Price}\t|\t{books[i].PageCount}");

                        file.WriteLine(line);
                    } 
                } else
                {
                    file.WriteLine("Empty List");
                }
            }
        }
    }
}

// truksta ToString uzkloti
// tvarkingos lenteles
