namespace library.Services;

public interface IClock
{
    DateTime UtcNow {get; }
}