namespace MyOopApp;

public class Employee
{
    public string ?firstName;
    public string ?lastName;
    public int age;
    public string ?position;
    private float salary;
    public void SetSalary(float salary)
    {
        this.salary = salary;
    }
    public float GetSalary()
    {
        return salary;
    }
    public string GetInfo()
    {
        return $"{lastName} {firstName} has {age} years old. His position is {position}, and his salary is ${salary} per month.";
    }

}
