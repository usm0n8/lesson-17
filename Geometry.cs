using System;

namespace lesson_17_hometask;

public static class Geometer
{
    public static void CircleArea(double radius)
    {
        System.Console.WriteLine(3.14 * (radius * radius));
    }
    public static void CirclePerimetr(double rad)
    {
        System.Console.WriteLine(2 * 3.14 * rad);
    }
}