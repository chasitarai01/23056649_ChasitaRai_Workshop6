// See https://aka.ms/new-console-template for more information

using Workshop_6;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle rect = new Rectangle();

            rect.Length = 10;
            rect.Breadth = 5;

            Console.WriteLine(rect.ShowDetails());
            Console.WriteLine("Area: " + rect.GetArea());
            Console.WriteLine("Perimeter: " + rect.GetPerimeter());
        }
    }
}
