using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapeFactory.Interfaces;

namespace ShapeFactory.Shapes;

public class Circle : IShape
{
    public double Radius { get; private set; }
    public string Name => "Circle";

    public Circle(double radius)
    {
        if (radius <= 0)
        {
            throw new ArgumentException("Radius must be positive.", nameof(radius));
        }
        Radius = radius;
    }

    public double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }

    public double CalculatePerimeter()
    {
        return 2 * Math.PI * Radius;
    }

    public string GetDescription()
    {
        return $"Circle with radius {Radius:F2}, area {CalculateArea():F2}, perimeter {CalculatePerimeter():F2}";
    }
}
