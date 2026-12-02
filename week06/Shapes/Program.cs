using System;

class Program
{
    static void Main(string[] args)
    {
        Square square = new Square("blue", 4);
        Rectangle rectangle = new Rectangle("yellow", 8, 4);
        Circle circle = new Circle("red", 5);

        List<Shape> shapes = new List<Shape>(){square, rectangle, circle};

        foreach(Shape item in shapes)
        {
            Console.WriteLine($"Color: {item.GetColor()} | Area: {item.GetArea()}");
        }

    }
}