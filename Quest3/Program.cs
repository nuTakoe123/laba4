using System;
using System.Collections.Generic;
using System.Linq;

public interface IShape
{
    double GetArea();
    double GetPerimeter();
    void Draw();
}

class Circle : IShape
{
    private double _radius;

    public Circle(double radius)
    {
        _radius = radius;
    }

    public double GetArea() => Math.PI * _radius * _radius;

    public double GetPerimeter() => 2 * Math.PI * _radius;

    public void Draw()
    {
        Console.WriteLine("Drawing Circle");
    }
}

class Rectangle : IShape
{
    private double _width;
    private double _height;

    public Rectangle(double width, double height)
    {
        _width = width;
        _height = height;
    }

    public double GetArea() => _width * _height;

    public double GetPerimeter() => 2 * (_width + _height);

    public void Draw()
    {
        Console.WriteLine("Drawing Rectangle");
    }
}

class Triangle : IShape
{
    private double _a, _b, _c;

    public Triangle(double a, double b, double c)
    {
        _a = a;
        _b = b;
        _c = c;
    }

    public double GetPerimeter() => _a + _b + _c;

    public double GetArea()
    {
        double p = GetPerimeter() / 2;
        return Math.Sqrt(p * (p - _a) * (p - _b) * (p - _c));
    }

    public void Draw()
    {
        Console.WriteLine("Drawing Triangle");
    }
}

class Program
{
    static void Main()
    {
        List<IShape> shapes = new List<IShape>
        {
            new Circle(3),
            new Circle(5),
            new Rectangle(4, 6),
            new Rectangle(2, 3),
            new Triangle(3, 4, 5),
            new Triangle(5, 5, 6)
        };

        Console.WriteLine("=== Исходный список ===");
        foreach (var shape in shapes)
        {
            shape.Draw();
            Console.WriteLine($"Area: {shape.GetArea():F2}");
            Console.WriteLine($"Perimeter: {shape.GetPerimeter():F2}");
            Console.WriteLine();
        }

        Console.WriteLine("=== Отсортировано по площади ===");
        var sorted = shapes.OrderBy(s => s.GetArea());

        foreach (var shape in sorted)
        {
            shape.Draw();
            Console.WriteLine($"Area: {shape.GetArea():F2}");
            Console.WriteLine($"Perimeter: {shape.GetPerimeter():F2}");
            Console.WriteLine();
        }
    }
}