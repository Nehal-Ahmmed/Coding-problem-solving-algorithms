using System;

class online_shopping_user_account{

    class UserProfile{
        //data members: all are private
        private static int count=0;
        private string userId;
        private string password="";
        private string email;
        private double accountBalance=0;

         //constructor
        public UserProfile(string email,string password, double accountBalance){
            count++;
            userId="USR"+count.ToString("D3")+"abc@bd";
            this.email=(email.Contains("@"))? email : "";
            this.accountBalance=accountBalance;
            this.password=password;
        }

        //properties
        public string UserId{
            get{ return userId; }
        }
        public string Email{
            get{return email;}
            set{email=value;}
        }
        public double AccountBalance{
            get{return accountBalance;}
        }
        public string Password{
            set{password=value;}
        }

        //methods
        public double AddBalance(double addAmount){
            return accountBalance+=addAmount;
        }
        public double MakePurchase(double price){
            if(price<accountBalance)
            return accountBalance-=price;
            else{
                Console.WriteLine("You do not have sufficient balance to buy it");
                return accountBalance;
            }
        }
        public void ChangeEmail(string newEmail){
            if(newEmail.Contains("@")) email=newEmail;
            else Console.WriteLine("Please write a valid email");
        }
        public bool Authenticate(string pass){
           return password==pass;
        }

    }
    public static void run(){
        UserProfile user1= new UserProfile("nhbhuiyan2003@gmail.com","2304097",1000);
            Console.WriteLine("Current User Profile details: \n");
            Console.WriteLine("userId: "+user1.UserId);
            Console.WriteLine("Current email: "+user1.Email);
            Console.WriteLine("Current balance: "+user1.AccountBalance);

          //using methods and getter setter
            Console.WriteLine("\n");
            Console.WriteLine("Editing and adding functionalities:");
            Console.WriteLine("\n");
            Console.WriteLine("Adding balance to your account: "+user1.AddBalance(800));
            Console.WriteLine("After making purchase ,Your current balance is :"+user1.MakePurchase(600));
            user1.ChangeEmail("mhbhuiyan2003@gamil.com");
            Console.WriteLine("Email id after change: "+user1.Email);
            bool isValidId=user1.Authenticate("2304097");
             Console.WriteLine("Your given password is matched: "+isValidId);
    }
}