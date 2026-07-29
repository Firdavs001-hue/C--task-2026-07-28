namespace MyOopApp;

public class Person
{
    public int Age;
    public string ?Name;
    public string ?LastName;

    public void GetInfo()
    {
        Console.WriteLine($"{LastName} {Name} has {Age} years old!");
    }
}
