using MyOopApp;
// task 1
Console.WriteLine("====== task1 ======");
Person person = new Person();
person.Age = 26;
person.Name = "Firdavs";
person.LastName = "Khudoyorov";

person.GetInfo();

// task 2
Console.WriteLine("====== task2 ======");
Post post = new Post();
post.SetPost("It's about football");
post.AddLike();
post.AddLike();
post.AddComment("  First comment.");
post.AddComment("  Second comment");
post.GetInfo();

// task 3
Console.WriteLine("====== task3 ======");
Player player = new Player("Firdavs", 98, "defender", "Bars");
player.AssistGoal("Somon");
player.ScoreGoal();
player.GetInfo();

// task 4
Console.WriteLine("====== task4 ======");
Employee employee = new Employee();
employee.age = 26;
employee.position = "teacher";
employee.lastName = "Khudoyorov";
employee.firstName = "Firdavs";
employee.SetSalary(2855f);
Console.WriteLine($"Slalry: ${employee.GetSalary()}");
Console.WriteLine($"{employee.GetInfo()}");

