// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;

public abstract class BankAccount{

    protected int cust_id;
    protected string cust_name;
    protected string city;
    protected int acc_no;
    protected int balance;
    protected string account_type;
    
    public void inputData(int cust_id,string cust_name,string city,int acc_no,int balance,string account_type){
        this.cust_id = cust_id;
        this.cust_name = cust_name;
        this.city = city;
        this.acc_no = acc_no;
        this.balance = balance;
        this.account_type = account_type;
    }

    public void displayData(){
        Console.WriteLine(cust_id);
        Console.WriteLine(cust_name);
        Console.WriteLine(city);
        Console.WriteLine(acc_no);
        Console.WriteLine(balance);
        Console.WriteLine(account_type);
    }

    public abstract void deposit(int dmoney);

    public abstract void withdraw(int wmoney);
}

public class SavingsAccount:BankAccount{

    public override void deposit(int dmoney){
        balance += dmoney;
        Console.WriteLine("Deposit successfull, Total balance is "+balance);
    }
    
    public override void withdraw(int wmoney){
        if(balance<1000){
            Console.WriteLine("Account balance insufficient");
            return;
        }

        balance -= wmoney;
        Console.WriteLine("Withdrawl successfull, Total balance is "+balance);
    }
}

public class Interest1:SavingsAccount{
    int interestPercent = 2;
    public void calInterest(){
        int interest = (balance * interestPercent) / 100;
        Console.WriteLine(interest);
    }
}

public class CurrentAccount:BankAccount{

    public override void deposit(int dmoney){
        balance += dmoney;
        Console.WriteLine("Deposit successfull, Total balance is "+balance);
    }
    
    public override void withdraw(int wmoney){
        if(balance<1000){
            Console.WriteLine("Account balance insufficient");
            return;
        }

        balance -= wmoney;
        Console.WriteLine("Withdrawl successfull, Total balance is "+balance);
    }
}

public class Interest2:CurrentAccount{
    int interestPercent = 4;
    public void calInterest(){
        int interest = (balance * interestPercent) / 100;
        Console.WriteLine(interest);
    }
}

public class HelloWorld {
    public static void Main(string[] args) {
        Console.WriteLine("Enter 1 for savings account");
        Console.WriteLine("Enter 2 for current account");

        BankAccount obj = null;

        int accountNum = int.Parse(Console.ReadLine());

        if(accountNum == 1){
             obj = new Interest1();
        }else if(accountNum == 2){
             obj = new Interest2();
        }
    
        while(true){

            Console.WriteLine("Welcome to the Banking Portal");
            Console.WriteLine("Kindly Select one option");
            Console.WriteLine("1.Input Customer Data");
            Console.WriteLine("2.Display Customer Data");
            Console.WriteLine("3.Deposit Money");
            Console.WriteLine("4.Withdraw Money");
            Console.WriteLine("5.Find interest on your principal");
            Console.WriteLine("6.Exit");
         
            // Console.WriteLine("Enter the number");
            int num = int.Parse(Console.ReadLine());
            
            switch(num){
                case 1:
                    Console.WriteLine("Enter ID,name,city,account_no,balance,account_type");
                    string[] s = Console.ReadLine().Split(' ');
                    obj.inputData(int.Parse(s[0]),s[1],s[2],int.Parse(s[3]),int.Parse(s[4]),s[5]);
                    break;
                case 2:
                    obj.displayData();
                    break;
                case 3:
                    Console.WriteLine("Enter value of money to deposit");
                    int dmoney = int.Parse(Console.ReadLine());
                    obj.deposit(dmoney);
                    Console.WriteLine("Money deposited");
                    break;
                case 4:
                    Console.WriteLine("Ente money to be withdrawn");
                    int wmoney = int.Parse(Console.ReadLine());
                    obj.withdraw(wmoney);
                    Console.WriteLine("Money withdrawn");
                    break;
                case 5:
                    if(accountNum==1){
                        Interest1 i = new Interest1();
                        i.calInterest();
                    }else if(accountNum==2){
                        Interest2 i = new Interest2();
                        i.calInterest();
                    }
                    break;
                case 6:
                    return;
                    
                    
            }
        }









        
    }
}
