using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapeFactory.Interfaces;
using ShapeFactory.Shapes;

namespace ShapeFactory.Factories;

public class RectangleFactory : ShapeFactory
{
    private readonly double _width;
    private readonly double _height;

    public RectangleFactory(double width, double height)
    {
        _width = width;
        _height = height;
    }

    public override IShape CreateShape()
    {
        return new Rectangle(_width, _height);
    }
}
