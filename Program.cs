using Assignment2._2._3;
namespace Assignment2._2._3
{ 
public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Choose a shape to calculate area:");
        Console.WriteLine("1. Circle");
        Console.WriteLine("2. Square");
        Console.Write("Enter your choice (1-2): ");

        int choice = int.Parse(Console.ReadLine());

        Shape shape = null; // Will hold the chosen shape

        switch (choice)
        {
            case 1:
                shape = new Circle();
                Console.Write("Enter Circle ID: ");
                shape.Id = int.Parse(Console.ReadLine());

                Console.Write("Enter Circle Name: ");
                shape.Name = Console.ReadLine();

                Console.Write("Enter Circle Color: ");
                shape.Color = Console.ReadLine();

                Console.Write("Enter Circle Radius: ");
                ((Circle)shape).Radius = double.Parse(Console.ReadLine());
                break;

            case 2:
                shape = new Square();
                Console.Write("Enter Square ID: ");
                shape.Id = int.Parse(Console.ReadLine());

                Console.Write("Enter Square Name: ");
                shape.Name = Console.ReadLine();

                Console.Write("Enter Square Color: ");
                shape.Color = Console.ReadLine();

                Console.Write("Enter Side of Square: ");
                ((Square)shape).Side = double.Parse(Console.ReadLine());
                break;

            default:
                Console.WriteLine("Invalid choice!");
                return;
        }

        // Display result
        Console.WriteLine($"\nShape Details:");
        Console.WriteLine($"ID: {shape.Id}, Name: {shape.Name}, Color: {shape.Color}");
        Console.WriteLine($"Calculated Area: {shape.CalculateArea()}");
    }
}
}
