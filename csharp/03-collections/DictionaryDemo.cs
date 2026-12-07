// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;
using System.Collections.Generic;

public class HelloWorld {
    public static void Main(string[] args) {
        // Console.WriteLine ("Try clicking the Run button.");

        Dictionary<int,string> map = new Dictionary<int,string>();

        map.Add(1,"arpit");
        map.Add(2,"aryan");
        map.Add(3,"ayush");
        map.Add(4,"amit");

        Console.WriteLine(map[2]);
        Console.WriteLine(map.ContainsKey(1));
        Console.WriteLine(map.ContainsValue("arpit"));
        Console.WriteLine(string.Join(",",map));

        if(map.TryGetValue(4,out string name)){
            Console.WriteLine(name);
        }else{
            Console.WriteLine("Student not found");
        }

        map.Remove(2);
        Console.WriteLine(string.Join(",",map));
        Console.WriteLine(map.Count);

        foreach(KeyValuePair<int,string> student in map){
            Console.WriteLine(student.Key+" : "+student.Value);
        }





        
    }
}
