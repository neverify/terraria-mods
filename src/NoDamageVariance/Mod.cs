using NoDamageVariance.Features;
using Terraria.Testing;
using Utils;

namespace NoDamageVariance;

public class Mod : ModBase<Mod, Config>
{
    protected override void OnInitialize() =>
        DebugOptions.NoDamageVar = Instance.Config.DisableDamageVariance;

    public override void OnConfigChanged() => DamageVariance.Update();
}
