var rectangle1 = new Rectangle(10, 10);
var calculator = new ShapesMeasurementsCalculator();
Console.WriteLine($"Width is  {rectangle1.Width}");
Console.WriteLine($"Height is  {rectangle1.Height}");
Console.WriteLine($"Area is {calculator.CalculateRectangleArea(rectangle1)}");
Console.WriteLine($"Circumference is {calculator.CalculateRectangleCircumference(rectangle1)}");

// var rectangle2 = new Rectangle(20, 33);
// Console.WriteLine($"Width is  {rectangle2.Width}");
// Console.WriteLine($"Height is  {rectangle2.Height}");
// Console.WriteLine($"Area is {rectangle2.CalculateArea()}");
// Console.WriteLine($"Circumference is {rectangle2.CalculateCircumference()}");


// primary constructor
internal class Rectangle(int height, int width)
{
    public int Height = height;
    public int Width = width;
}

internal class ShapesMeasurementsCalculator
{
    public int CalculateRectangleCircumference(Rectangle rectangle)
    {
        return 2 * rectangle.Width * rectangle.Height;
    }

    public int CalculateRectangleArea(Rectangle rectangle)
    {
        return rectangle.Width * rectangle.Height;
    }
}