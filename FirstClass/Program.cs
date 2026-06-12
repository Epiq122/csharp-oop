var rectangle1 = new Rectangle(10, 10);
Console.WriteLine($"Width is  {rectangle1.Width}");
Console.WriteLine($"Height is  {rectangle1.Height}");
Console.WriteLine($"Area is {rectangle1.CalculateArea()}");
Console.WriteLine($"Circumference is {rectangle1.CalculateCircumference()}");

var rectangle2 = new Rectangle(20, 33);
Console.WriteLine($"Width is  {rectangle2.Width}");
Console.WriteLine($"Height is  {rectangle2.Height}");
Console.WriteLine($"Area is {rectangle2.CalculateArea()}");
Console.WriteLine($"Circumference is {rectangle2.CalculateCircumference()}");


// primary constructor
internal class Rectangle(int height, int width)
{
    public int Height = height;
    public int Width = width;

    public int CalculateCircumference()
    {
        return 2 * Width * Height;
    }

    public int CalculateArea()
    {
        return Width * Height;
    }
}