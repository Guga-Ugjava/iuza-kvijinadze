using BankSystem.Services.Helpers;

namespace BankSystem.Services.Generators;

public class BasedOnTickUniqueNumberGenerator : IUniqueNumberGenerator
{
    private readonly DateTime startingPoint;

    public BasedOnTickUniqueNumberGenerator(DateTime startingPoint)
    {
        this.startingPoint = startingPoint;
    }

    public string Generate()
    {
        var elapsedTicks = DateTime.UtcNow.Ticks - this.startingPoint.Ticks;
        return elapsedTicks.ToString(System.Globalization.CultureInfo.InvariantCulture).GenerateHash();
    }
}

