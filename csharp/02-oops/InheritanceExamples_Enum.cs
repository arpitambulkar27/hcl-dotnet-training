// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;

class A{
    public void showA(){
        Console.WriteLine("Class A");
    }
}

class B:A{
    public void showB(){
        Console.WriteLine("Class B");
    }
}

class C:B{
    public void showC(){
        Console.WriteLine("Class C");
    }
}

class Vehicle{
    public void moves(){
        Console.WriteLine("Used to transport");
    }
}

class Car:Vehicle{
    public void moves1(){
        Console.WriteLine("Used for people transportation");
    }
}

class Truck:Vehicle{
    public void moves2(){
        Console.WriteLine("Used for goods transportation");
    }
}

abstract class Animal{
    public abstract void sound();
    public void sleep(){
        Console.WriteLine("Animal is Sleeping");
    }
}

class Dog:Animal{
    public override void sound(){
        Console.WriteLine("Dog barks");
    }
}

abstract class Parent{
    public abstract void m1();
    public abstract void m2();

    public void m3(){
        Console.WriteLine("M3 method implementation");
    }
}

abstract class childA:Parent{
    public override void m1(){
        Console.WriteLine("M1 method implementation");
    }

    public override abstract void m2();
}

class Gchild:childA{
    public override void m2(){
        Console.WriteLine("M2 method implementation");
    }
}

interface IAnimal{
    void sound();
}

class Dog : IAnimal{
    public void sound(){
        Console.WriteLine("Dog barks");
    }
}

enum Days{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

public class HelloWorld {
    public static void Main(string[] args) {

        Days today = Days.Monday;
        Console.WriteLine(today);
    Dog d = new Dog();
    d.sound();

        Gchild g = new Gchild();
        g.m1();
        g.m2();
        g.m3();
        Dog d = new Dog();
        d.sound();
        d.sleep();
        Console.WriteLine ("Try clicking the Run button.");
        B b = new B();
        b.showA();
        b.showB();

        C c = new C();
        c.showA();
        c.showB();
        c.showC();

        Car c = new Car();
        c.moves1();

        Truck t = new Truck();
        t.moves2();
    }
}
