// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;
using System.Collections.Generic;


public class HelloWorld {
    public static void Main(string[] args) {
        Console.WriteLine ("Try clicking the Run button.");
        HashSet<int> nums = new HashSet<int>();
        nums.Add(20);
        nums.Add(20);
        nums.Add(30);
        nums.Add(20);
        nums.Add(10);

        foreach(int n in nums){
            Console.WriteLine(n);
        }

        // Console.WriteLine(nums.Contains(20));
         HashSet<int> set1 = new HashSet<int>(){10,20,30};
         HashSet<int> set2 = new HashSet<int>(){20,30,40,50};

        set1.UnionWith(set2);

        set2.IntersectWith(set1);

        Console.WriteLine("Union is:");
        foreach(int n in set1){
            Console.Write(n+" ");
        }

        Console.WriteLine();
        
        Console.WriteLine("Intersection is:");
        foreach(int n in set2){
           Console.Write(n+" ");;
        }

        except-> removes the ele from set1 which are in set2
        set1.ExceptWith(set2);
         foreach(int n in set1){
            Console.Write(n+" ");
        }

    }
}
