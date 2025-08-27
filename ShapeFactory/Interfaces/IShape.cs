using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeFactory.Interfaces;

public interface IShape
{
    string Name { get; }
    double CalculateArea();
    double CalculatePerimeter();
    string GetDescription();
}
