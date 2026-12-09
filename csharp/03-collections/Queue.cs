using System;
using System.Collections.Generic;

public class Queue
{
    public static void Main()
    {
        Queue<string> q = new Queue<string>();

        q.Enqueue("Rahul");
        q.Enqueue("Priya");
        q.Enqueue("Amit");

        Console.WriteLine("Waiting Customers:");

        foreach (string customer in q)
        {
            Console.WriteLine(customer);
        }
        Console.WriteLine("/nServing Customer");
        string servedCustomer = q.Dequeue();


        Console.WriteLine(servedCustomer + " Served");

        Console.WriteLine("/nNext Customer:");

        if (q.Count > 0)
        {
            Console.WriteLine(q.Peek());
        }

        Console.WriteLine("/nRemaining Customers:");

        foreach (string customer in q)
        {
            Console.WriteLine(customer);
        }

    }
}