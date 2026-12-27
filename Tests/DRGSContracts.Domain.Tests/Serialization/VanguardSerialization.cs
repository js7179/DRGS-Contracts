using System.Text.Json;
using DRGSContracts.Domain;
using Artifact = DRGSContracts.Domain.Artifact;

namespace Domain.Tests.Serialization;

public class VanguardSerialization
{
    private static readonly JsonSerializerOptions JsonOptions = new() { 
        AllowOutOfOrderMetadataProperties = true
    };

    [Test]
    public async Task GoodDocument_Deserializes()
    {
        var input = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "TestData", "Serialization", "good.json"));
        var mission = JsonSerializer.Deserialize<MissionBase>(input, JsonOptions);

        await Assert.That(mission).IsNotNull();
        await Assert.That(mission).IsTypeOf<VanguardContract>();
        
        var vc = (VanguardContract)mission!;
        using (Assert.Multiple())
        {
            await Assert.That(vc.Id).IsEqualTo("FB-123-456");
            await Assert.That(vc.Biome).IsEqualTo(Biome.CrystallineCaverns);
            await Assert.That(vc.SubclassLock).IsEqualTo(PlayerSubclass.EngineerTinkerer);
            await Assert.That(vc.StartTime).IsEqualTo(new DateTimeOffset(2026, 01, 01, 06, 00, 00, TimeSpan.Zero));
            await Assert.That(vc.EndTime).IsEqualTo(new DateTimeOffset(2026, 01, 02, 06, 00, 00, TimeSpan.Zero));
            await Assert.That(vc.ScrapedAt).IsEqualTo(new DateTimeOffset(2026, 11, 28, 03, 46, 00, TimeSpan.Zero));
            
            await Assert.That(vc.IsMutatorMadness).IsFalse();
            await Assert.That(vc.Mutators).IsEquivalentTo([Mutator.BigBrain, Mutator.WeakSignal]);

            var wc = vc.WeaponConstraints;
            
            await Assert.That(wc.AreUnlocksEarly).IsTrue();
            await Assert.That(wc.WeaponSlots).IsEqualTo(6);
            await Assert.That(wc.StartingWeapon).IsEqualTo(Weapon.ColetteCooker);
            await Assert.That(wc.OnlyTags)
                .IsEquivalentTo([WeaponTags.Acid, WeaponTags.Fire, WeaponTags.Electric, WeaponTags.Cold]);
            await Assert.That(wc.BannedTags).IsEquivalentTo([WeaponTags.Projectile, WeaponTags.Kinetic]);

            await Assert.That(vc.ArtifactConstraints.StartingArtifacts).IsEquivalentTo([Artifact.ChemistKit]);
            await Assert.That(vc.ArtifactConstraints.BannedArtifacts).IsEquivalentTo([Artifact.PiercingProjectiles]);

        }
        
    }
}