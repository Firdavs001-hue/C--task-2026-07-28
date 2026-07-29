using System.Net;

namespace MyOopAppH;

public class Athor
{
    public string ?name;
    public int age;
    public string ?nationaliry;
    public Athor(){}
    public Athor(string name, int age)
    {
        this.name = name;
        this.age = age;
    }
    public Athor(string name, int age, string nationaliry)
    {
        this.name = name;
        this.age = age;
        this.nationaliry = nationaliry;
    }

    public string GetName()
    {
        return name;
    }
    public int GetAge()
    {
        return age;
    }
    public string GetNationality()
    {
        return nationaliry;
    }
    public void Introduce()
    {
        Console.WriteLine($"Меня зовут {name}. Мне {age} лет. Я из {nationaliry}.");
    }

}
