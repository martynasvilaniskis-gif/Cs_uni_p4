using System;
using System.Collections.Generic;
using System.Text;

namespace Library
{
    public class Student
    {
        public string Name { get; set; }
        public List<Book> Books { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name"> students name </param>
        /// <param name="books"> list of books the student has </param>
    public Student(string name, List<Book> books)
        {
            Name = name;
            Books = books;
        }
    }
}
