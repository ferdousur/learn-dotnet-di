//services.cs


public class SingletonRandomNumberService : IRandomNumberService
{
    private readonly int _randomNumber;
    public Guid Id { get; } = Guid.NewGuid();

    public SingletonRandomNumberService()
    {
        _randomNumber=new Random().Next(1, 100); 
    }
    public int GetNumbers() => _randomNumber; 
}



public class TransientRandomNumberService : IRandomNumberService
{
    private readonly int _randomNumber; 
    public Guid Id { get; } = Guid.NewGuid();

    public TransientRandomNumberService()
    {
        _randomNumber=new Random().Next(1, 100); 
    }
    public int GetNumbers() => _randomNumber; 
}


public class ScopedRandomNumberService : IRandomNumberService
{
    private readonly int _randomNumber; 
    public Guid Id { get; } = Guid.NewGuid();

    public ScopedRandomNumberService()
    {
        _randomNumber=new Random().Next(1, 100); 
    }
    public int GetNumbers() => _randomNumber; 
}