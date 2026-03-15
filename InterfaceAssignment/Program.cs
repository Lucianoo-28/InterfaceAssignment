using System;

// Interface that defines a Quit method
public interface IQuittable
{
    // Method declaration
    void Quit();
}

// Employee class that implements the interface
public class Employee : IQuittable
{
    // Property to store employee name
    public string Name { get; set; }

    // Property to store employee ID
    public int Id { get; set; }

    // Implementation of the Quit method
    public void Quit()
    {
        // Message displayed when Quit is called
        Console.WriteLine(Name + " has quit the company.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create an object using the interface type (polymorphism)
        IQuittable employee = new Employee { Name = "John", Id = 1 };

        // Call the Quit method
        employee.Quit();

        // Keep console open
        Console.ReadLine();
    }
}