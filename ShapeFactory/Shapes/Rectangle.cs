using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapeFactory.Interfaces;

namespace ShapeFactory.Shapes;

public class Rectangle : IShape
{
    public double Width { get; private set; }
    public double Height { get; private set; }
    public string Name => "Rectangle";

    public Rectangle(double width, double height)
    {
        if (width <= 0)
        {
            throw new ArgumentException("Width must be positive.", nameof(width));
        }
        if (height <= 0)
        {
            throw new ArgumentException("Height must be positive.", nameof(height));
        }
        Width = width;
        Height = height;
    }

    public double CalculateArea()
    {
        return Width * Height;
    }

    public double CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }

    public string GetDescription()
    {
        return $"Rectangle with width {Width:F2}, height {Height:F2}, area {CalculateArea():F2}, perimeter {CalculatePerimeter():F2}";
    }
}
