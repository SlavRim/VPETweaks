using JetBrains.Annotations;

namespace VPETweaks;

/// <summary>
///     Marks a recipe as a recycling recipe: every ingredient is broken down into
///     <see cref="yield" /> of its cost list (rounded randomly).
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public sealed class RecycleExtension : DefModExtension
{
    /// <summary>Fraction of each cost list entry that is returned.</summary>
    public float yield = 0.5f;

    public IEnumerable<Thing> MakeProducts(IEnumerable<Thing> ingredients)
    {
        var totals = new Dictionary<ThingDef, float>();
        foreach (var ingredient in ingredients)
        {
            var costs = ingredient.def.CostListAdjusted(ingredient.Stuff);
            if (costs is null)
                continue;
            foreach (var cost in costs)
            {
                totals.TryGetValue(cost.thingDef, out var count);
                totals[cost.thingDef] = count + (cost.count * ingredient.stackCount * Mod.Settings.RecycleYield);
            }
        }

        foreach (var (def, count) in totals.Select(pair => (pair.Key, pair.Value)))
        {
            var remaining = GenMath.RoundRandom(count);
            while (remaining > 0)
            {
                var product = ThingMaker.MakeThing(def);
                product.stackCount = Math.Min(remaining, def.stackLimit);
                remaining -= product.stackCount;
                yield return product;
            }
        }
    }

    public override IEnumerable<string> ConfigErrors()
    {
        foreach (var error in base.ConfigErrors())
            yield return error;
        if (yield is <= 0f or > 1f)
            yield return $"{nameof(yield)} must be in (0, 1], got {yield}.";
    }
}
