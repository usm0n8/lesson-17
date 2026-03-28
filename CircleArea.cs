using System;
using System.Data.SqlTypes;

namespace lesson_17_hometask;

public static class Geometry
{
    public static void CircleArea(double radius)
    {
        System.Console.WriteLine(3.14 * (radius * radius));
    }
    public static void CirclePerimetr(double rad)
    {
        System.Console.WriteLine(2 * 3.14 * rad);
    }
    public static void RectangleArea(double length, double width)
    {
        System.Console.WriteLine(length * width);
    }
    public static void RectanglePerimeter(double length, double width)
    {
        System.Console.WriteLine(2 * (length + width));
    }
    public static void TriangleArea(double base1, double height)
    {
        System.Console.WriteLine(0.5 * base1 * height);
    }
    public static void TrianglePerimeter(double side1, double side2, double side3)
    {
        System.Console.WriteLine(side1 + side2 + side3);
    }
}