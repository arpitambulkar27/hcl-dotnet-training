using System;
using System.Collections.Generic;

public class Stack
{
    static void Main()
    {
        Stack<string> actions = new Stack<string>();

        actions.Push("Type Hello");
        actions.Push("Change Font");
        actions.Push("Make bold");
        actions.Push("Change color");

        Console.WriteLine("Current Actions:");

        foreach (string action in actions)
        {
            Console.WriteLine(action);
        }
        Console.WriteLine();

        Console.WriteLine("Undo Operation:");

        string lastAction = actions.Pop();

        Console.WriteLine("Undo: " + lastAction);
        Console.WriteLine();
        Console.WriteLine("Remaining Actions:");

        foreach (string action in actions)
        {
            System.Console.WriteLine(action);
        }
    }
}