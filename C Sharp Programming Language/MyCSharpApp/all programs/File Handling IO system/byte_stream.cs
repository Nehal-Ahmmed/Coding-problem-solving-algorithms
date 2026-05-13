using System;
using System.Text;
class Byte_Stream
{

    //'using' keyword: auto complete=> flush and close
    public static void createFile()
    {
        using (FileStream fs = new FileStream("data.txt", FileMode.Create))
        {
            Console.WriteLine("Write your passage: ");
            string? str = Console.ReadLine();
            //parse it in byte form
            byte[] data = Encoding.UTF8.GetBytes(str);

            //write it
            fs.Write(data, 0, data.Length);
            fs.Close();
            Console.WriteLine("has been created");
        }
    }

    public static void readFile()
    {
        using (FileStream fs = new FileStream("data.txt", FileMode.Open))
        {
            //hold byte value
            byte[] buffer = new byte[fs.Length];
            //read the file
            fs.Read(buffer, 0, buffer.Length);
            //convert buffer to string
            string str = Encoding.UTF8.GetString(buffer);
            Console.WriteLine("collected string: " + str);
        }
    }

    //without 'using' keyword : use flash and seek to complete task read wriite using single stream

    public static void withoutUsing()
    {
        FileStream fs = new FileStream("data3.txt", FileMode.Create);

        string str = "hi this is nehal. ";
        byte[] data = Encoding.UTF8.GetBytes(str);
        fs.Write(data, 0, data.Length);
        Console.WriteLine("created");

        fs.Flush();

        //file reading
        fs.Seek(0, SeekOrigin.Begin);

        string str2;
        byte[] buffer = new byte[fs.Length];
        fs.Read(buffer, 0, buffer.Length);
        str2 = Encoding.UTF8.GetString(buffer);
        Console.WriteLine(str2);


    }
    
}