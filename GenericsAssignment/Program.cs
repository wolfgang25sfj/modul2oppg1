using System;
using System.Linq;  // Added for potential LINQ use (optional here)

namespace GenericsAssignment
{
    // Simple custom class for demonstration
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return $"{Name} ({Age} years)";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Generics Assignment Demo ===\n");

            // Part 1: Generic class with strings (works with 'class' constraint)
            var stringContainer = new Container<string>();
            stringContainer.Save("Hello");
            stringContainer.Save("world");
            string[] strings = stringContainer.RetrieveAll();
            Console.WriteLine($"Strings ({stringContainer.Count} items): {string.Join(", ", strings)}");

            // Part 1: With custom Person (demonstrates object types)
            var personContainer = new Container<Person>();
            personContainer.Save(new Person("Alice", 30));
            personContainer.Save(new Person("Bob", 25));
            Person[] people = personContainer.RetrieveAll();
            // Fixed: Cast to IEnumerable<object> to resolve Join ambiguity
            Console.WriteLine($"People ({personContainer.Count} items): {string.Join(", ", (IEnumerable<object>)people)}");

            // Part 2: Using interface for polymorphism
            IStorable<string> storable = new Container<string>();  // Interface reference
            storable.Save("Assignment");
            storable.Save("done!");
            string[] result = storable.RetrieveAll();
            Console.WriteLine($"\nVia Interface ({storable.Count} items): {string.Join(", ", result)}");

            // Note: Trying intContainer would fail due to 'class' constraint—remove it to test primitives

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}