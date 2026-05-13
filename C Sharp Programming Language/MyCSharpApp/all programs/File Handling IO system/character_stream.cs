using System;
using System.Text;

class Character_stream
{
    public static void writeFile()
    {
        string? str = Console.ReadLine();
        using (StreamWriter writer = new StreamWriter("data2.txt"))
        {
            writer.Write(str);
            writer.WriteLine(str);
            Console.WriteLine("written");
        }
    }

    public static void readFile()
    {

        using (StreamReader reader = new StreamReader("data2.txt"))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }

        //alternative
        StreamReader streamReader = new StreamReader("data3.txt");
        string str = streamReader.ReadToEnd();
        Console.WriteLine(str);

    }
}