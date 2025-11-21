class Person
{
    public string Name { get; set; }
    public int Age { get; private set; }
    public string Email { get; }

    public Person(string name, int age, string email)
    {
        Name = name;
        Age = age;
        Email = email;
    }
}

class Calculator : ICalculator
{
    public double Value { get; set; }

    public double Add(double a, double b)
    {
        return a + b;
    }

    public double Subtract(double a, double b)
    {
        return a - b;
    }
}

interface ICalculator
{
    double Add(double a, double b);
    double Subtract(double a, double b);
}

class Vehicle
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public bool IsRunning { get; private set; }

    public void Start()
    {
        IsRunning = true;
    }
}

