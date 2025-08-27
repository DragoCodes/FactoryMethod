using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapeFactory.Interfaces;

namespace ShapeFactory.Factories;

public abstract class ShapeFactory
{
    public abstract IShape CreateShape();

    public virtual string CreateAndDescribe()
    {
        IShape shape = CreateShape();
        return shape.GetDescription();
    }
}
