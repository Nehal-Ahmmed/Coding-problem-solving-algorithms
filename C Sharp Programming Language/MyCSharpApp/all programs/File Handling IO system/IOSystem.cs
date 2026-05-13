using System;
using System.IO;
using System.Text;

class IOSystem
{
    public static void createFileByteStream()
    {
        using (FileStream fs = new FileStream("data.bin", FileMode.Create))
        {
            string Message = "Hi I am Nehal Ahmmed Bhuiyan";
            byte[] data = Encoding.UTF8.GetBytes(Message);

            fs.Write(data, 0, data.Length);
            Console.WriteLine("File creation completed");
        }
    }

    public static void readFileByteStream()
    {
        using (FileStream fs = new FileStream("data.bin", FileMode.Open))
        {

            byte[] buffer = new byte[fs.Length];
            int bytesRead = fs.Read(buffer, 0, buffer.Length);

            string content = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine("Read data is: " + content);
        }
    }

    public static void writeFileCharStream()
    {
        using (StreamWriter writer = new StreamWriter("characterStreamData.txt"))
        {
            writer.WriteLine("Hello, Character Stream!"); // Write a line
            writer.Write("This is on the same line. ");   // Write without a newline
            writer.WriteLine(42);                         // Write a number (converted to text)
            Console.WriteLine("Text written to file using StreamWriter.");
        }
    }

    public static void readFileCharStream()
    {
        string line;
        int lineNum = 1;

        using (StreamReader reader = new StreamReader("characterStreamData.txt"))
        {
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine($"Line {lineNum} : {line}");
                lineNum++;
            }
        }
    }
}