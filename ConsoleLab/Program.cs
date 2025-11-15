namespace ConsoleLab
{
    internal class Program
    {
        static void Main(string[] args) {
            Rectangle rectangle = new Rectangle(4, 6);
            Console.WriteLine($"Rectangle Area: {rectangle.GetArea()}");
            Console.WriteLine($" Rectangle Perimetr:{rectangle.GetPerimetr()}");


            Triangle triangle = new Triangle(1, 3);
            Console.WriteLine($"Triangle Area: {triangle.GetArea()}");
            Console.WriteLine($"Triangle Perimetr: {triangle.GetPerimetr()}");

            Square square = new Square(2);
            Console.WriteLine($"Square Area: {square.GetArea()}");
            Console.WriteLine($"Square Perimetr:{square.GetPerimetr()}");



        }
    }
}
