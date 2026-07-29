namespace MyOopAppH;

public class Country
{
    private string ?name;
    private string ?capital;
    private string ?officialLanguage;
    private int population;
    public Country(string name)
    {
        this.name = name;
    }
    public Country(string name, int population, string capital, string officialLanguage)
    {
        this.name = name;
        this.capital = capital;
        this.population = population;
        this.officialLanguage = officialLanguage;
    }
    public void SetCapital(string capital)
    {
        this.capital = capital;
    }
    public string GetCapital()
    {
        return capital;
    }
    public void SetOfficialLanguage(string officialLanguage)
    {
        this.officialLanguage = officialLanguage;
    }
    public string GetOfficialLanguage()
    {
        return officialLanguage;
    }
    public void SetPopulation(int population)
    {
        this.population = population;
    }
    public int GetPopulation()
    {
        return population;
    }
    public void SetName(string name)
    {
        this.name = name;
    }
    public string GetName()
    {
        return name;
    }
}
