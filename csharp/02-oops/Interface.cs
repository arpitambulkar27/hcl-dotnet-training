interface IAnimal{
    void sound();
}

class Dog : IAnimal{
    public void sound(){
        Console.WriteLine("Dog barks");
    }
}

public class HelloWorld {
    public static void Main(string[] args) {

    Dog d = new Dog();
    d.sound();
}
