using System;

class memory_stream
{
    public static void main()
    {
        MemoryStream memoryStream = new MemoryStream();
        StreamWriter streamWriter = new StreamWriter(memoryStream);

        streamWriter.Write("Hi this is nehal reporting streamWriteer using memory Stream");
        streamWriter.Flush();
        Console.WriteLine("data in memory");



        memoryStream.Position = 0;

        StreamReader streamReader = new StreamReader(memoryStream);
        string str = streamReader.ReadToEnd();
        Console.WriteLine(str);

        //cleaning
        streamReader.Close();
        streamWriter.Close();
    }
}