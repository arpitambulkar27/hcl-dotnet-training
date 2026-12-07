// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;

public class BankAccount{

    protected int cust_id;
    protected string cust_name;
    protected string city;
    protected int acc_no;
    protected int balance;
    
    public void inputData(int cust_id,string cust_name,string city,int acc_no,int balance){
        this.cust_id = cust_id;
        this.cust_name = cust_name;
        this.city = city;
        this.acc_no = acc_no;
        this.balance = balance;
    }

    public void displayData(){
        Console.WriteLine(cust_id);
        Console.WriteLine(cust_name);
        Console.WriteLine(city);
        Console.WriteLine(acc_no);
        Console.WriteLine(balance);
    }

    public void deposit(int dmoney){
        balance += dmoney;
    }

    public void withdraw(int wmoney){
        balance -= wmoney;
    }
}

public class SavingsAccount:BankAccount{
    
    public void withdraw(int wmoney){
        if(balance<1000){
            Console.WriteLine("Account balance insufficient");
            return;
        }

        balance -= wmoney;
    }
}

public class HelloWorld {
    public static void Main(string[] args) {
    SavingsAccount obj = new SavingsAccount();
        while(true){
         
            Console.WriteLine("Enter the number");
            int num = int.Parse(Console.ReadLine());
            
            switch(num){
                case 1:
                    Console.WriteLine("Enter ID,name,city,account_no,balance");
                    string[] s = Console.ReadLine().Split(' ');
                    obj.inputData(int.Parse(s[0]),s[1],s[2],int.Parse(s[3]),int.Parse(s[4]));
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
                default :
                    break;
                    
                    
            }
        }









        
    }
}
