using System;
using System.Collections.Generic;

public class Employee
{
    Dictionary<int, string> map = new Dictionary<int, string>();

    public void AddEmployee(int id, string name)
    {
        map.Add(id, name);
        Console.WriteLine("Employee Added");
    }

    public string SearchEmp(int id)
    {
        if (map.ContainsKey(id))
            return map[id];

        return "Employee Not Found";
    }

    public void Display()
    {
        foreach (KeyValuePair<int, string> employee in map)
        {
            Console.WriteLine(employee.Key + " : " + employee.Value);
        }
    }

    public void Remove(int id)
    {
        if (map.Remove(id))
            Console.WriteLine("Employee Removed");
        else
            Console.WriteLine("Employee Not Found");
    }

    public static void Main(string[] args)
    {
        Employee emp = new Employee();
        int choice;

        do
        {
            Console.WriteLine("\nWelcome to Employee Portal");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. Search Employee");
            Console.WriteLine("3. Display All Employees");
            Console.WriteLine("4. Remove Employee");
            Console.WriteLine("5. Exit");

            Console.Write("Enter Choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Employee ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Employee Name: ");
                    string name = Console.ReadLine();

                    emp.AddEmployee(id, name);
                    break;

                case 2:
                    Console.Write("Enter Employee ID: ");
                    id = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine(emp.SearchEmp(id));
                    break;

                case 3:
                    emp.Display();
                    break;

                case 4:
                    Console.Write("Enter Employee ID: ");
                    id = Convert.ToInt32(Console.ReadLine());

                    emp.Remove(id);
                    break;

                case 5:
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }

        } while (choice != 5);
    }
}
