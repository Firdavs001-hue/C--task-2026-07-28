namespace MyOopApp;

public class Player
{
    private string ?name;
    private int number;
    private string ?position;
    private string ?team;

    private string ?assiter;

    public void ScoreGoal()
    {
        Console.WriteLine($"{name} whicn has the number {number} scored the goal.");
    }
    public void AssistGoal(string playerNmae)
    {
        assiter = playerNmae;
    }
    public Player(string name, int number, string position, string team)
    {
        this.name = name;
        this.number = number;
        this.position = position;
        this.team = team;
    }
    public void GetInfo()
    {
        Console.WriteLine($"The player has a number {number}, his name {name}. He plays in {position} position. Assis was from {assiter}");
    }
}
