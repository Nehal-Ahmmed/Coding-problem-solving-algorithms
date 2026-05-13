using System;
using System.Text;

class binary_reader_writer
{
    public static void main()
    {
        BinaryWriter binaryWriter = new BinaryWriter(File.Open("binary.txt", FileMode.Create));

        binaryWriter.Write(1234);
        binaryWriter.Close();
    }
}