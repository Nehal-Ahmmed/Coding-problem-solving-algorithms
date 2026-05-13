using System;

class Q5
{

    class Book
    {
        public string title;
        public string author;

        public Book(string title)
        {
            this.title = title;
        }

        public Book(string title, string author)
        {
            this.title = title;
            this.author = author;
        }

        public override string ToString()
        {
            return $"Book Title: {title} & book Author: {author}";
        }
    }
    public static void q5()
    {
        int n;
        Console.WriteLine("number of books : ");
        n = int.Parse(Console.ReadLine());
        Book[] books = new Book[n];
        int i = 0;
        string title;
        string author;
        while (i < n)
        {
            Console.WriteLine("Book title: ");
            title = Console.ReadLine();
            Console.WriteLine("Book Author: ");
            author = Console.ReadLine();
            if (string.IsNullOrEmpty(author))
                books[i] = new Book(title);
            else
                books[i] = new Book(title, author);

            i++;
        }

        foreach (Book b in books)
        {
            Console.WriteLine(b);
        }
    }
}