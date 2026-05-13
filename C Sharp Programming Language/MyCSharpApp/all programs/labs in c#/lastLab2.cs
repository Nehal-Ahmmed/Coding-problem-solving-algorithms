// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;

class BankAccount{
    public int currentBalance=0;
    
    public void Deposit(int a){
        try{
            if(a<=0){
                throw new ArgumentOutOfRangeException("deposit","deposit Amount is not valid");
            }else{
                currentBalance= currentBalance+a;
            }
        }catch(ArgumentOutOfRangeException ex){
            Console.WriteLine(ex.Message);
        }
    }
    
    
    public void Withdraw(int w){
         try{
            if(w<=0){
                throw new ArgumentOutOfRangeException("withdraw","withdraw amount is not valid");
            }else if(w>=currentBalance){
                throw new ArgumentOutOfRangeException("withdraw","insufficient Current account balance");            }
            else{
                currentBalance=currentBalance-w;
            }
        }catch(ArgumentOutOfRangeException ex){
            Console.WriteLine(ex.Message);
        }
    }
    
    public void CheckBalance(){
         try{
            if(currentBalance<0){
                throw new ArgumentOutOfRangeException("amoutnt","Amount is not valid");
            }else{
        Console.WriteLine("CurrentBalance is :"+currentBalance);
            }
        }catch(ArgumentOutOfRangeException ex){
            Console.WriteLine(ex.Message);
        }
    }
}

public class HelloWorld
{
    public static void main(string[] args)
    {
        BankAccount b1= new BankAccount();
         b1.Deposit(1000);
         b1.Withdraw(100);
         Console.WriteLine("Data of user 1");
        b1.CheckBalance();
        
        BankAccount b2= new BankAccount();
         b2.Deposit(1000);
         b2.Withdraw(2000);
         Console.WriteLine("Data of user 2");
        b2.CheckBalance();
        
        BankAccount b3= new BankAccount();
         b3.Deposit(500);
         b3.Withdraw(-500);
         Console.WriteLine("Data of user 3");
        b3.CheckBalance();

    }
}