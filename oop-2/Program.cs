using System;

struct Person
{
    public string Name;
    public int Age;
}

struct Point
{
    public double X;
    public double Y;
}

struct Rectangle
{
    private double width;
    private double height;

    public double Width
    {
        get { return width; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Width cannot be negative");
                return;
            }
            width = value;
        }
    }

    public double Height
    {
        get { return height; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Height cannot be negative");
                return;
            }
            height = value;
        }
    }

    public double Area
    {
        get { return width * height; }
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Width: {width}, Height: {height}, Area: {Area}");
    }
}

class Program
{
    static void Main()
    {
       
        Person[] persons = new Person[3];

        persons[0] = new Person { Name = "Ali", Age = 25 };
        persons[1] = new Person { Name = "Sara", Age = 30 };
        persons[2] = new Person { Name = "Omar", Age = 22 };

        foreach (var p in persons)
        {
            Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
        }

        Console.WriteLine("------------------------------------");

        
        Point p1 = new Point();
        Point p2 = new Point();

        Console.Write("Enter X for point 1: ");
        p1.X = double.Parse(Console.ReadLine());

        Console.Write("Enter Y for point 1: ");
        p1.Y = double.Parse(Console.ReadLine());

        Console.Write("Enter X for point 2: ");
        p2.X = double.Parse(Console.ReadLine());

        Console.Write("Enter Y for point 2: ");
        p2.Y = double.Parse(Console.ReadLine());

        double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
        Console.WriteLine("Distance = " + distance);

        Console.WriteLine("------------------------------------");

        
        Person[] pp = new Person[3];
        for (int i = 0; i < 3; i++)
        {
            pp[i] = new Person();
            Console.Write("Enter name: ");
            pp[i].Name = Console.ReadLine();
            Console.Write("Enter age: ");
            pp[i].Age = int.Parse(Console.ReadLine());
        }

        Person oldest = pp[0];
        if (pp[1].Age > oldest.Age) oldest = pp[1];
        if (pp[2].Age > oldest.Age) oldest = pp[2];

        Console.WriteLine("Oldest: " + oldest.Name + " - " + oldest.Age);

        Console.WriteLine("------------------------------------");

        
        Rectangle r = new Rectangle();

        Console.Write("Enter width: ");
        r.Width = double.Parse(Console.ReadLine());

        Console.Write("Enter height: ");
        r.Height = double.Parse(Console.ReadLine());

        r.DisplayInfo();
    }
}

