using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.VisualStudio.TestTools.UnitTesting.Logging;
using ShapeFactory.Factories;
using ShapeFactory.Interfaces;
using ShapeFactory.Shapes;

namespace UnitTests;

[TestClass]
public class ShapeFactoryUnitTests
{
    [TestMethod]
    [Priority(1)]
    [TestCategory("Factory Pattern")]
    public void Test1_FactoryCreatesCorrectShapes()
    {
        Logger.LogMessage("Running Test1_FactoryCreatesCorrectShapes");

        IShape circle = new CircleFactory(3.0).CreateShape();
        IShape rectangle = new RectangleFactory(4.0, 5.0).CreateShape();
        IShape triangle = new TriangleFactory(3.0, 4.0, 5.0).CreateShape();

        Assert.IsInstanceOfType(circle, typeof(Circle));
        Assert.IsInstanceOfType(rectangle, typeof(Rectangle));
        Assert.IsInstanceOfType(triangle, typeof(Triangle));

        Assert.AreEqual(Math.PI * 9, circle.CalculateArea(), 0.001);
        Assert.AreEqual(20.0, rectangle.CalculateArea());
        Assert.AreEqual(6.0, triangle.CalculateArea(), 0.001);

        Assert.AreEqual(6 * Math.PI, circle.CalculatePerimeter(), 0.001);
        Assert.AreEqual(18.0, rectangle.CalculatePerimeter());
        Assert.AreEqual(12.0, triangle.CalculatePerimeter());
    }

    [TestMethod]
    [Priority(1)]
    [TestCategory("Polymorphism")]
    public void Test2_PolymorphicBehavior()
    {
        Logger.LogMessage("Running Test2_PolymorphicBehavior");

        ShapeFactory.Factories.ShapeFactory[] factories = {
            new CircleFactory(2.0),
            new RectangleFactory(3.0, 4.0),
            new TriangleFactory(5.0, 12.0, 13.0)
        };

        foreach (ShapeFactory.Factories.ShapeFactory factory in factories)
        {
            IShape shape = factory.CreateShape();
            Assert.IsNotNull(shape);
            Assert.IsTrue(shape.CalculateArea() > 0);
            Assert.IsTrue(shape.CalculatePerimeter() > 0);
            Assert.IsNotNull(shape.GetDescription());
            Assert.IsTrue(shape.GetDescription().Contains(shape.Name));
        }
    }

    [TestMethod]
    [Priority(2)]
    [TestCategory("Error Handling")]
    public void Test3_InvalidParameterHandling()
    {
        Logger.LogMessage("Running Test3_InvalidParameterHandling");

        Assert.ThrowsException<ArgumentException>(() =>
            new CircleFactory(-1.0).CreateShape());

        Assert.ThrowsException<ArgumentException>(() =>
            new RectangleFactory(0, 5.0).CreateShape());

        Assert.ThrowsException<ArgumentException>(() =>
            new TriangleFactory(1.0, 2.0, 5.0).CreateShape());
    }

    [TestMethod]
    [Priority(2)]
    [TestCategory("Template Method")]
    public void Test4_CreateAndDescribeTemplateMethod()
    {
        Logger.LogMessage("Running Test4_CreateAndDescribeTemplateMethod");

        var factory = new CircleFactory(4.0);
        string description = factory.CreateAndDescribe();

        Assert.IsTrue(description.Contains("Circle"));
        Assert.IsTrue(description.Contains("4.00"));
        Assert.IsTrue(description.Contains("area"));
        Assert.IsTrue(description.Contains("perimeter"));
    }
}
