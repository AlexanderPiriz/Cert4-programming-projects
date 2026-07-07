// See https://aka.ms/new-console-template for more information
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Movie movie1 = new Movie("The Shawshank Redemption", "Frank Darabont", 1994);
        Console.WriteLine("Movie :" + movie1.Title);
        Console.WriteLine("Director: " + movie1.Director);
        Console.WriteLine("Release Year: " + movie1.Releaseyear);
        
    }

    class Movie
    {
        private string title;
        private string director;
        private int releaseyear;

        public Movie(string aTitle, string aDirector, int aReleaseyear)
        {
            title = aTitle;
            director = aDirector;
            releaseyear = aReleaseyear;
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Director
        {
            get { return director; }
            set { director = value; }
        }

        public int Releaseyear
        {
            get { return releaseyear; }
            set { releaseyear = value; }
        }
    }
}
