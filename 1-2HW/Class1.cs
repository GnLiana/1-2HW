using System;
using System.Runtime.InteropServices;

class Program
{
    [DllImport("MathLibrary.dll")]
    public static extern double Add(double a, double b);

    [DllImport("MathLibrary.dll")]
    public static extern double Subtract(double a, double b);

    [DllImport("MathLibrary.dll")]
    public static extern double Multiply(double a, double b);

    [DllImport("MathLibrary.dll")]
    public static extern double Divide(double a, double b);

    static void Main()
    {

        Console.WriteLine($"5 + 3 = {Add(5, 3)}");
        Console.WriteLine($"10 - 4 = {Subtract(10, 4)}");
        Console.WriteLine($"6 * 7 = {Multiply(6, 7)}");
        Console.WriteLine($"8 / 2 = {Divide(8, 2)}");
        Console.WriteLine($"8 / 0 = {Divide(8, 0)}");
    }
}