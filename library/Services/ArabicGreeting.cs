namespace library.Services;

public class ArabicGreeting : IGreetingService
{
    public string Greet(string name)
    {
        return $"hello {name} in arabic";
    }
}