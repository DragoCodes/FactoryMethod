using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapeFactory.Interfaces;
using ShapeFactory.Shapes;

namespace ShapeFactory.Factories;

public class TriangleFactory : ShapeFactory
{
    private readonly double _sideA;
    private readonly double _sideB;
    private readonly double _sideC;

    public TriangleFactory(double sideA, double sideB, double sideC)
    {
        _sideA = sideA;
        _sideB = sideB;
        _sideC = sideC;
    }

    public override IShape CreateShape()
    {
        return new Triangle(_sideA, _sideB, _sideC);
    }
}
