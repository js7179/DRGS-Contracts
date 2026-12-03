using System.Reflection;
using DRGSContracts.Domain;

namespace Domain.Tests;

public class MutatorMetadataTests
{
    public static IEnumerable<Mutator> AllMutators() => Enum.GetValues<Mutator>();
    
    private static MutatorInfoAttribute? InfoOf(Mutator mutator) => 
        typeof(Mutator).GetField(mutator.ToString())?.GetCustomAttribute<MutatorInfoAttribute>();

    [Test]
    [MethodDataSource(nameof(AllMutators))]
    public async Task Mutator_HasAttribute(Mutator mutator)
    {
        await Assert.That(InfoOf(mutator)).IsNotNull();
    }
    
    [Test]
    [MethodDataSource(nameof(AllMutators))]
    public async Task Mutator_HasNonemptyName(Mutator mutator)
    {
        var name = InfoOf(mutator)?.Name;

        await Assert.That(string.IsNullOrWhiteSpace(name)).IsFalse();
    }
    
    [Test]
    [MethodDataSource(nameof(AllMutators))]
    public async Task Mutator_HasNonemptyDescription(Mutator mutator)
    {
        var description = InfoOf(mutator)?.Description;

        await Assert.That(string.IsNullOrWhiteSpace(description)).IsFalse();
    }
    
    [Test]
    public async Task Mutator_AllNamesUnique()
    {
        var duplicates = Enum.GetValues<Mutator>()
            .GroupBy(m => InfoOf(m)?.Name)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        await Assert.That(duplicates).IsEmpty();
    }
}