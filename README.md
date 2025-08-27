# Factory Method Pattern: Shape Factory

![Build Status](https://img.shields.io/badge/build-passing-brightgreen)
![License](https://img.shields.io/badge/license-MIT-blue.svg)

This project is a classic implementation of the *Factory Method* design pattern using C# and .NET. It provides a flexible and decoupled way to create objects (in this case, different geometric shapes) without exposing the complex creation logic to the client.

---

## ✨ Key Features

* *Shape Interface (IShape)*: A common contract for all shapes, ensuring they all have methods for calculating area and perimeter.
* *Concrete Implementations*: Circle, Rectangle, and Triangle classes that implement the IShape interface.
* *Robust Validation*: Includes parameter validation to prevent the creation of invalid shapes (e.g., a circle with a negative radius or a triangle that violates the triangle inequality theorem).
* *Abstract Factory (ShapeFactory)*: Defines the abstract CreateShape() factory method.
* *Concrete Factories*: CircleFactory, RectangleFactory, and TriangleFactory provide specific implementations for creating each shape.
* *Unit Tests*: Comprehensive unit tests built with MSTest to verify the functionality of each factory and shape.

---

## 📐 Design Pattern Overview

The *Factory Method* is a creational design pattern that provides an interface for creating objects in a superclass, but allows subclasses to alter the type of objects that will be created.

In this project:
1.  The ShapeFactory class is the abstract "Creator". It declares the factory method CreateShape() that returns an IShape object.
2.  The CircleFactory, RectangleFactory, and TriangleFactory classes are the concrete "Creators". They override the base factory method to return a specific, concrete product (Circle, Rectangle, or Triangle).
3.  The client code can work with any concrete factory through the abstract ShapeFactory class and create shapes through the IShape interface, without being tightly coupled to the concrete shape classes.

---

## 📁 Project Structure

FactoryMethod/
├── ShapeFactory/
│   ├── Interfaces/
│   │   └── IShape.cs
│   ├── Shapes/
│   │   ├── Circle.cs
│   │   ├── Rectangle.cs
│   │   └── Triangle.cs
│   └── Factories/
│       ├── ShapeFactory.cs
│       ├── CircleFactory.cs
│       ├── RectangleFactory.cs
│       └── TriangleFactory.cs
└── UnitTests/
├── ShapeFactoryUnitTests.cs
└── UnitTests.csproj


---
## 🏗️ UML Class Diagram
![UML Class Diagram](UMLdiagram.png)
---
## 🚀 How to Use

To use the factories, you simply instantiate the factory for the shape you want and call the CreateShape() method.

```csharp
using ShapeFactory.Factories;
using ShapeFactory.Interfaces;
using System;

public class Program
{
    public static void Main(string[] args)
    {
        // 1. Choose a factory and provide the required parameters.
        var rectangleFactory = new RectangleFactory(10, 5);

        // 2. Use the factory to create the shape object. The client only needs to know about IShape.
        IShape myRectangle = rectangleFactory.CreateShape();

        // 3. Use the created shape.
        Console.WriteLine(myRectangle.GetDescription());
        // Output: Rectangle with width 10.00, height 5.00, area 50.00, perimeter 30.00

        // You can also use the template method from the base factory
        string description = rectangleFactory.CreateAndDescribe();
        Console.WriteLine(description);
    }
}
✅ Running the Tests
Open the FactoryMethodDemo.sln solution file in Visual Studio.

Open the Test Explorer (navigate to Test > Test Explorer).

Click the Run All Tests button.

🛠️ Technologies Used
.NET

C#

MSTest (for unit testing)

