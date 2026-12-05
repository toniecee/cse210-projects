using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Square square = new Square("Red", 4);
        Console.WriteLine($"Square - Color: {square.GetColor()}, Area: {square.GetArea():F2}");

        Rectangle rectangle = new Rectangle("Blue", 5, 3);
        Console.WriteLine($"Rectangle - Color: {rectangle.GetColor()}, Area: {rectangle.GetArea():F2}");

        Circle circle = new Circle("Green", 2.5);
        Console.WriteLine($"Circle - Color: {circle.GetColor()}, Area: {circle.GetArea():F2}");

        List<Shape> shapes = new List<Shape>
        {
            square,
            rectangle,
            circle
        };

        Console.WriteLine("\nShapes in List:");
        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"Color: {shape.GetColor()} | Area: {shape.GetArea():F2}");
        }
    }
}