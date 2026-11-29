using System.Globalization;
using common2;

namespace assigment._05.route;

class Program
{
    static void Main(string[] args)
    {
       #region q1

        //Add a private string password = "secret"; field to a Book class. Try to print it from Main
        // (outside the class). What happens, and why?

        // Book book1 = new Book();
        // string password = book1.password; //not accessible beacuse it has private access modifier
        //
        // Console.WriteLine(password);
        #endregion

        #region q2

        //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
        // Why?
        //Book stock = new Book();
        // stock = Book.copiesInStock;
        // Console.WriteLine(stock);//its internal cannot be accessable
        //                          //in main because it considered another profect

        #endregion

        #region q3

        //Add a public string Title; field to Book. Set it and print it from Main.

        // Book myBook = new Book();
        // myBook.title = "c#";
        // Console.WriteLine(myBook.title);

        #endregion

        #region q4

        //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
        // assign it Genre.Science, and print it.
        // Book myBook = new Book();
        // myBook.genre = Genre.Science;
        // Console.WriteLine(myBook.genre);
        #endregion

        #region q5

        //Using the Genre enum above, print the underlying int value of
        // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

        // Console.WriteLine((int)Genre.Fiction);
        // Console.WriteLine((int)Genre.Science);
        // Console.WriteLine((int)Genre.NonFiction);
        #endregion

        #region q6

        //Given int genreNumber = 1;, cast it into a Genre value and print the result.
        // int genreNumber = 1;
        // Genre mybook = (Genre)genreNumber;
        // Console.WriteLine(mybook);

        #endregion

        #region q7

        //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

        // Genre genre = Genre.Fiction;
        // string genreName = genre.ToString();
        // Console.WriteLine(genre);
        #endregion


        #region q8
//Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
        // print the result.
        // string genreText = "Science";
        // Console.WriteLine(Enum.Parse<Genre>(genreText));
        // //بيطلع اتنين ناتج و مش عارفه السبب
        

        #endregion

        #region q9

        // Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
        //     attempt the conversion. Print "Unknown genre" if it fails.

        // string genreText = "Mystery";
        // if (Enum.IsDefined(typeof(Genre), genreText))
        // {
        //     Console.WriteLine("it's found");
        // }
        // else
        // {
        //     Console.WriteLine("Unknown genre");
        // }
       
        
        #endregion
    }
}