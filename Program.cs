using Library;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.ConstrainedExecution;

namespace Library
{
    class Program
    {
        const string CFd1 = @"Student1.txt";
        const string CFd2 = @"Student2.txt";
        const string CFr = @"Results.txt";
        static void Main(string[] args)
        {
            Console.WriteLine("Current directory:");
            Console.WriteLine(Environment.CurrentDirectory);

            Console.WriteLine("Student1 full path:");
            Console.WriteLine(Path.GetFullPath(CFd1));
            Console.WriteLine("Student1 exists: " + File.Exists(CFd1));

            Console.WriteLine("Student2 full path:");
            Console.WriteLine(Path.GetFullPath(CFd2));
            Console.WriteLine("Student2 exists: " + File.Exists(CFd2));

            Console.WriteLine("Results full path:");
            Console.WriteLine(Path.GetFullPath(CFr));

            List<Book> firstStudentsBooks = InOut.ReadBooks(CFd1);
            List<Book> secondStudentsBooks = InOut.ReadBooks(CFd2);

            string firstStudent = "Jonas Jonaitis";
            string secondStudent = "Petras Petraitis";

            if (File.Exists(CFr)) File.Delete(CFr);

            InOut.PrintBooks(CFr, firstStudentsBooks, firstStudent);
            InOut.PrintBooks(CFr, secondStudentsBooks, secondStudent);

            List<Book> allExpensiveBooks = new List<Book>();

            Calculations.IncludeExpensiveBookInNewList(firstStudentsBooks, allExpensiveBooks);
            Calculations.IncludeExpensiveBookInNewList(secondStudentsBooks, allExpensiveBooks);

            InOut.PrintBooks(CFr, allExpensiveBooks, "Expensive Book(s)");

            List<Book> allBooks = Calculations.CombineBooks(firstStudentsBooks, secondStudentsBooks);

            Book firstExpensiveBook = Calculations.FindFirstExpensiveBook(allBooks);

            List<Book> selectedBooks = Calculations.BooksWithPageCountNotLargerThan(
                allBooks,
                firstExpensiveBook.PageCount
            );

            InOut.PrintBooks(
                CFr,
                selectedBooks,
                "Books where page count is not larger than first expensive book page count"
            );

            Console.WriteLine("Enter maximum allowed book price:");
            double userPrice = Convert.ToDouble(Console.ReadLine());

            Calculations.RemoveBooksMoreExpensiveThan(selectedBooks, userPrice);

            InOut.PrintBooks(
                CFr,
                selectedBooks,
                "Books after removing books more expensive than entered price"
            );

            Calculations.SortByAuthorAndPrice(selectedBooks);

            InOut.PrintBooks(
                CFr,
                selectedBooks,
                "Books sorted by author and price"
            );

            Console.WriteLine("Finished. Results written to Results.txt");
        }
    }
}