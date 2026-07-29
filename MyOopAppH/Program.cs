using MyOopAppH;

Console.WriteLine("====== task 1 ======");
// task 1
Rectengle rectengle =  new Rectengle();
rectengle.width = 10;
rectengle.height = 15;
rectengle.color = "red";
Console.WriteLine($"Area: {rectengle.Area()}");
Console.WriteLine($"Perimeter: {rectengle.Perimetr()}");

Console.WriteLine("====== task 2 ======");
// task 2
Register register = new Register("Firdavs", "Khudoyorov", "fed_2026", "88888888");
register.LogIn("fed_2026", "88888888");
register.GetFullInfo();
register.LogOut();
register.GetFullInfo();

Console.WriteLine("====== task 3 ======");
// task 3
Athor athor = new Athor("Firdavs", 26, "pamirian");
Console.WriteLine($"{athor.GetAge} -- {athor.GetName} -- {athor.GetNationality}");
athor.Introduce();

Console.WriteLine("====== task 4 ======");
// task 4
Country country1 = new Country("Tajikistan");
country1.SetCapital("Dushanbe");
country1.SetOfficialLanguage("tajik");
country1.SetPopulation(10000000);
Console.WriteLine($"{country1.GetName()} capital is {country1.GetCapital()} and its population {country1.GetPopulation()}. Officialy language in {country1.GetName()} is {country1.GetOfficialLanguage()} language.");
