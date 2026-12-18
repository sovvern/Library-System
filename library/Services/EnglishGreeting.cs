namespace library.Services;

public class EnglishGreeting : IGreetingService
{
    public string Greet(string name)
    {
        return $"HELLO {name}";
    }
}