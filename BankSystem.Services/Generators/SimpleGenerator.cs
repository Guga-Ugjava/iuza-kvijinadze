using BankSystem.Services.Helpers;

namespace BankSystem.Services.Generators;

public sealed class SimpleGenerator : IUniqueNumberGenerator
{
    private static readonly Lazy<SimpleGenerator> LazyInstance = new(() => new SimpleGenerator());
    private long lastNumber;

    private SimpleGenerator()
    {
        this.lastNumber = 1234567890;
    }

    public static SimpleGenerator Instance => LazyInstance.Value;

    public string Generate()
    {
        this.lastNumber++;
        return this.lastNumber.ToString(System.Globalization.CultureInfo.InvariantCulture).GenerateHash();
    }
}

