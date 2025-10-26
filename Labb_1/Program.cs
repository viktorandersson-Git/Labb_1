namespace Labb_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle circle1 = new Circle(5);
            Circle circle2 = new Circle(6);

            Console.WriteLine($"Cirklen nummer 1 har arean: {circle1.GetAreaCircle()}.");
            Console.WriteLine($"Cirklen nummer 2 har arean: {circle2.GetAreaCircle()}.");
            Console.WriteLine();
            Console.WriteLine($"Sfären nummer 1 har arean: {circle1.GetVolumeSphere()}.");
            Console.WriteLine($"Sfären nummer 2 har arean: {circle2.GetVolumeSphere()}.");
            Console.WriteLine();
            Triangle triangle1 = new Triangle(2, 3, 4);
            Triangle triangle2 = new Triangle(5, 5, 5);
            Console.WriteLine($"Triangel nummer 1 har arean: {triangle1.GetAreaTriangle()}.");
            Console.WriteLine($"Triangel nummer 2 har arean: {triangle2.GetAreaTriangle()}.");
        }
    }
}
