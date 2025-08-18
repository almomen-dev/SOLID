namespace SOLID_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle rectangle = new Rectangle(9.2, 2.3);
            AreaCalculator areacalculator = new AreaCalculator();


            double area = areacalculator.CalculateArea(rectangle);
            Console.WriteLine($"The Area of Rectangle is: {area}");
        }
    }
}


