// using System;



// class lastlab{

//     public class MyOopException: Exception{
//         public MyOopException(string Msg): base(Msg){}
//     }

//     public static void main(){



//         // try
//         // {
//         //     int[] ara= {1,2,3};
//         //     Console.WriteLine(ara[5]);
//         // }
//         // catch (IndexOutOfRangeException ex)
//         // {
//         //     Console.WriteLine(ex.Message);
//         // }



//         // int x=1;
//         // try
//         // {
//         //     int[] arr={1,2,3};
//         //     Console.WriteLine(arr[5]);
//         //      x= x/0;
//         // }
//         // catch (DivideByZeroException ex)
//         // {
//         //     Console.WriteLine(ex.Message);
//         // }
//         // catch(IndexOutOfRangeException ex){
//         //     Console.WriteLine(ex.Message);
//         // }
//         // catch(Exception ex){
//         //     Console.WriteLine(ex.Message)
//         // }


//         // int number = -1;
//         // try{
//         //     if(number<0){
//         //         throw new ArgumentOutOfRangeException("number","Enter Positive number");
//         //     }
//         // }catch(ArgumentOutOfRangeException ex){
//         //     Console.WriteLine("error caused by: "+ex.ParamName);
//         //     Console.WriteLine("error alert "+ex.Message);
//         // }


//         int n= -1;
//         try
//         {
//             if(n<0){
//                 throw new MyOopException("enter positive number");
//             }
//         }
//         catch (MyOopException ex)
//         {
//             Console.WriteLine("error: "+ex.Message);
//         }

//         finally{
//             Console.WriteLine("Program Executed");
//         }
//     }
// }