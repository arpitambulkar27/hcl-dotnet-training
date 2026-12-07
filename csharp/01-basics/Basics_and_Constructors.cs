// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;

public class Employee{
    public int eno;
    public string ename;
    public float sal;
}

public class Student{

    // public Student(string name){
    //     Console.WriteLine("Default constructor:"+ a);
    // }

    int a,b;

    public Student():this(10,20){}

    public Student(int a, int b){
        this.a = a;
        this.b = b;
    }

    public void show(){
        // Console.WriteLine("Hello everyone");
        Console.WriteLine("a = "+ a);
        Console.WriteLine("b = "+ b);
    }
}

public class HelloWorld {
    public static void Main() {
        // Console.WriteLine ("Try clicking the Run button.");
        // int a = 10;
        // int b = 20;
        // Console.Write("Hello World");
        // Console.WriteLine();
        // Console.Write("to c#");

        // int age = 22;
        // Console.WriteLine("My age is " + age);

        // int x = 5;
        // int y = 10;
        // Console.WriteLine($"Addition of x and y is {x + y}");
        // Console.WriteLine($"Addition of x and y is {x} + {y}");

        // int age = 22;
        // Console.WriteLine("My age is {0} and numbers are {1} and {2}",age,10,20);
        // int age = 22;
        // float marks = 75.83f;
        // double distance = 123.456;
        // decimal salary = 45000.501234888888888888811111111111111111111111111m;
        // char grade = 'A';
        // string name = "Arpit";
        // bool isPassed = true;

        // Console.WriteLine(age);
        // Console.WriteLine(marks);
        // Console.WriteLine(distance);
        // Console.WriteLine(salary);
        // Console.WriteLine(grade);
        // Console.WriteLine(name);
        // Console.WriteLine(isPassed);

        // string a = "100";
        // int b = Convert.ToInt32(a);
        // Console.WriteLine(b);

        // Console.WriteLine("Enter your name: ");
        // string name = Console.ReadLine();
        // Console.WriteLine(name);

        // Employee e = new Employee();
        
        // Console.Write("Enter the employee number: ");
        // e.eno = int.Parse(Console.ReadLine());

        // Console.Write("Enter employee name: ");
        // e.ename = Console.ReadLine();

        // Console.Write("Enter employee salary: ");
        // e.sal = float.Parse(Console.ReadLine());

        // Console.WriteLine("/nEmployee Details");
        // Console.WriteLine("Number" + e.eno);
        // Console.WriteLine("Name" + e.ename);
        // Console.WriteLine("Salary" + e.sal);

        // int[] nums = {1,2,3,4,5,6,7,8,9,10};

        // for(int i = 0; i < 5; i++){
        //     if(i==2)continue;
        //     Console.WriteLine(nums[i]+" "+nums[10 - i - 1]);
        // }

        // for(int i = 1,j = 10; i < j; i++,j--){
        //     Console.WriteLine(i+" "+j);
        // }

        // int[] arr = new int[5];

        // for(int i = 0; i < arr.Length; i++){
        //     arr[i] = int.Parse(Console.ReadLine());
        // }

        // for(int i = 0; i < arr.Length; i++){
        //     Console.Write(arr[i]);
        // }

        Student s = new Student();// Its allocated object
        s.show();
        // new Student("Alex").show(); // This is anonymous object
        
    }
}
