using System;
using System.Collections.Generic;
using System.Text;

namespace Library
{
    class Calculations
    {

        /// <summary>
        /// Method, that for every book in books compares their prices. Then returns that most expensivePrice
        /// </summary>
        /// <param name="books"> list of books </param>
        /// <returns> the most expensive price of the most expensive book </returns>
        private static double ExpensiveBookPrice(List<Book> books)
        {
            double expensivePrice = books[0].Price;
            foreach (Book book in books)
            {
                if (book.Price.CompareTo(expensivePrice) > 0)
                {
                    expensivePrice = book.Price;
                }
            }
            return expensivePrice;
        }

        /// <summary>
        /// Finds the most expensive price in the given book list and adds all books
        /// </summary>
        /// <param name="books"> list of books </param>
        /// <param name="newList"> list where most expensive book will be added </param>
        public static void IncludeExpensiveBookInNewList(List<Book> books, List<Book> newList)
        {
            double expensiveBookPrice = ExpensiveBookPrice(books);
            foreach (Book book in books)
            {
                if (expensiveBookPrice == book.Price) newList.Add(book);
            }
        }

        /// <summary>
        /// Combines two separate book lists into one new list.
        /// </summary>
        /// <param name="firstBooks"> books of first student </param>
        /// <param name="secondBooks"> books of second student </param>
        /// <returns> all the books in both lists </returns>
        public static List<Book> CombineBooks(List<Book> firstBooks, List<Book> secondBooks)
        {
            List<Book> allBooks = new List<Book>();

            foreach (Book book in firstBooks)
            {
                allBooks.Add(book);
            }

            foreach (Book book in secondBooks)
            {
                allBooks.Add(book);
            }

            return allBooks;
        }

        /// <summary>
        /// Finds and returns the first book with the highest price from the given list.
        /// If several books have the same highest price, only the first one found is returned.
        /// </summary>
        /// <param name="books"> list of books </param>
        /// <returns> the first most expensive book </returns>
        public static Book FindFirstExpensiveBook(List<Book> books)
        {
            Book expensiveBook = books[0];

            for (int i = 1; i < books.Count; i++)
            {
                if (books[i].Price > expensiveBook.Price)
                {
                    expensiveBook = books[i];
                }
            }

            return expensiveBook;
        }

        /// <summary>
        /// Creates and returns a new list containing only books whose page count
        /// is not larger than the given page limit.
        /// </summary>
        /// <param name="books"> list of all the books </param>
        /// <param name="pageLimit"> </param>
        /// <returns></returns>
        public static List<Book> BooksWithPageCountNotLargerThan(List<Book> books, int pageLimit)
        {
            List<Book> newList = new List<Book>();

            foreach (Book book in books)
            {
                if (book.PageCount <= pageLimit)
                {
                    newList.Add(book);
                }
            }

            return newList;
        }

        /// <summary>
        /// Removes from the given list all books whose price is greater than the specified price limit.
        /// </summary>
        /// <param name="books">The list of books from which expensive books will be removed.</param>
        /// <param name="priceLimit">The maximum allowed book price.</param>
        public static void RemoveBooksMoreExpensiveThan(List<Book> books, double priceLimit)
        {
            for (int i = books.Count - 1; i >= 0; i--)
            {
                if (books[i].Price > priceLimit)
                {
                    books.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// Sorts the given list of books by author name in alphabetical order.
        /// </summary>
        /// <param name="books">The list of books that will be sorted.</param>
        public static void SortByAuthorAndPrice(List<Book> books)
        {
            for (int i = 0; i < books.Count - 1; i++)
            {
                for (int j = i + 1; j < books.Count; j++)
                {
                    bool needToSwap = false;

                    if (books[j].Author.CompareTo(books[i].Author) < 0)
                    {
                        needToSwap = true;
                    }
                    else if (books[j].Author == books[i].Author &&
                             books[j].Price < books[i].Price)
                    {
                        needToSwap = true;
                    }

                    if (needToSwap)
                            {
                        Book temp = books[i];
                        books[i] = books[j];
                        books[j] = temp;
                            }
                        }
                    }
                }
            }
        }
