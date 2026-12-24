interface IShape
{
    double CalculateArea();
    double CalculatePerimeter();
}

class Circle : IShape
{
    private double r;

    public Circle(double r)
    {
        this.r = r;
    }

    public double CalculateArea()
    {
        return Math.PI * r * r;
    }

    public double CalculatePerimeter()
    {
        return 2 * Math.PI * r;
    }
}

class Rectangle : IShape
{
    private double a;
    private double b;

    public Rectangle(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

    public double CalculateArea()
    {
        return a * b;
    }

    public double CalculatePerimeter()
    {
        return 2 * (a + b);
    }
}

class Triangle : IShape
{
    private double a;
    private double b;
    private double c;

    public Triangle(double a, double b, double c)
    {
        this.a = a;
        this.b = b;
        this.c = c;
    }

    public double CalculateArea()
    {
        double p = CalculatePerimeter() / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    public double CalculatePerimeter()
    {
        return a + b + c;
    }
}
