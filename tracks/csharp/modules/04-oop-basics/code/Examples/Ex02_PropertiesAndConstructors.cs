// Example: kinds of properties, constructor chaining, primary constructors and required members.
// Module: csharp/04-oop-basics (basics)
// Tests: dotnet test --filter "FullyQualifiedName~PropertiesAndConstructors"
namespace Examples;

public class Product
{
    public string Name { get; set; } = "";          // auto-property: the compiler creates a hidden field
    public decimal Price { get; private set; }      // set only inside the class
    public string Sku { get; init; } = "";          // set only in a constructor or an object initializer
    public bool IsFree => Price == 0;               // computed property, no field

    public void Reprice(decimal price) => Price = price;
}

public class Rectangle
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public Rectangle(double side) : this(side, side) { }   // chaining: calls the other constructor
}

public class Counter(int start)
{
    public int Next() => start++;      // the parameter is visible in the whole class
}

public class Person
{
    public required string Name { get; init; }
    public int Age { get; init; }
}
