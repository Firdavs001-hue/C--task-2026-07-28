using System.Runtime.CompilerServices;

namespace MyOopAppH;

public class Register
{
    private string ?firstName;
    private string ?lastName;
    private string ?username;
    private string ?password;
    private bool isLoggedIn = false;
    public Register(string firstName, string lastName, string username, string password)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.password = password;
        this.username = username;
    }

    public void LogIn(string _username, string _password)
    {
        if(_username==username && _password == password)
        {
            isLoggedIn = true;
        }
    }
    public void LogOut()
    {
        isLoggedIn = false;
    }
    public void GetFullInfo()
    {
        Console.WriteLine($"{lastName} {firstName} -- {isLoggedIn}.");
    }
}
