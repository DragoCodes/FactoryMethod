using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapeFactory.Interfaces;
using ShapeFactory.Shapes;

namespace ShapeFactory.Factories;

public class CircleFactory : ShapeFactory
{
    private readonly double _radius;

    public CircleFactory(double radius)
    {
        _radius = radius;
    }

    public override IShape CreateShape()
    {
        return new Circle(_radius);
    }
}
