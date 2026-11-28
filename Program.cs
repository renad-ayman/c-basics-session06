
using System;

//Question 4
enum Genre
{
    Fiction,
    NonFiction,
    Science
}

//Question 1
class Book
{
    //Question 1
    private string Password = "secret";

    //Question 2
    internal int copiesInStock = 5;

    //Question 3
    public string Title { get; set; }

    //Question 4
    public Genre Genre { get; set; }
}

class program
{
    static void Main(string[] args)
    {
        //Question 1
        // compiler error because the Password field is private and cannot be accessed from outside the Book class.
        Book book = new Book();
        //Console.WriteLine(book.Password);

        //Question 2
        //Compiles successfully because the copiesInStock field is internal and can be accessed from within the same assembly.
        Console.WriteLine("Enter the number of copies you want to purchase: {0}", book.copiesInStock);

        //Question 3
        book.Title = "Clean Code";
        Console.WriteLine("Book Title: {0}", book.Title);

        //Question 4
        book.Genre = Genre.Science;
        Console.WriteLine("Genre: {0}", book.Genre);

        //Question 5
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        //Question 6
        int genreNumber = 1;
        Genre genre = (Genre)genreNumber;
        Console.WriteLine("Selected Genre: {0}", genre);

        //Question 7
        Genre genre1 = Genre.Fiction;
        string genreText1 = genre1.ToString();
        Console.WriteLine("Genre as string: {0}", genreText1);

        //Question 8
        string genreText2 = "Science";
        Genre genre2 = (Genre)Enum.Parse(typeof(Genre), genreText2);
        Console.WriteLine("Genre from string: {0}", genre2);

        //Question 9
        string genreText3 = "Mystery";

        if (Enum.TryParse(genreText3, out Genre genre3))
        {
            Console.WriteLine(genre3);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}
