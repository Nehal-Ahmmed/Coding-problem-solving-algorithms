
## default exceptions: 
    1. DivideByZeroWxception
    2. ArgumentException
    3. IndexOutOfRangeException
    4. NullReferenceException
    5. FileNotFoundException
    6. IOException => file reading or writing wxception
    7. FormatException => Invalid Number format
    8. OverFlowException => number format too large or  short




## properties of exception
    1. (Exception ex) Console.WriteLine(ex.Message)  =>>>>Print the message.

    2. ex.StackTrace =>>> print the sequence of method calls : like ->  at ExceptionPropertiesExample.Main() in Program.cs:line 6

    3. ex.Source =>>> [YourProjectName]