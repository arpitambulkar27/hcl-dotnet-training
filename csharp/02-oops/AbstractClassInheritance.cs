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

    public override abstract void m2(); //  we overrided m1 but not m2 so it will give error thats why we need to write like this public override abstract m2()
}


class Gchild:childA{
    public override void m2(){

      Console.WriteLine("M2 method implementation"); // now this will override the remaining abstract methods (m2), if it also doesn't want to then it should define its
     class as abstract one like the childA class and its child class will have to override it.
    }
}

public class HelloWorld {
    public static void Main(string[] args) {

        Gchild g = new Gchild();
        g.m1();
        g.m2();
        g.m3();
 }
}
