class Parent{
   int speed = 60;
   public virtual void bike(){
       sout("splendor"+speed); // gives 60;
   }
}

class Child{
   int speed = 80;// if this wasn't there then speed would be 60 as of parent.
   public override void bike(){
      sout("Shine"+speed); gives 80; but variables isn't overrided.
    }
}
