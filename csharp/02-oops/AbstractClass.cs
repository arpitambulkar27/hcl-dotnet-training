abstract class Animal{

    public abstract void sound();

    public void sleep(){
        Console.WriteLine("Animal is Sleeping");
    }
}

class Dog:Animal{
    public override void sound(){  // always write the override keyword when overriding method from abstract class.
        Console.WriteLine("Dog barks");
    }
}

public class HelloWorld {
    public static void Main(string[] args) {

        Dog d = new Dog();
        d.sound();
        d.sleep();
  }
}
