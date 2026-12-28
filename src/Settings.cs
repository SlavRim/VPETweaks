namespace VPETweaks;

public sealed class Settings : ModSettings
{
    public const float DefaultYield = 0.5f;

    /// <summary>Goodwill change with a faction whose member is mind controlled (negative).</summary>
    public const int MindControlGoodwill = -30;

    public const int DefaultWordOfAnimalsGoodwill = -30;

    /// <summary>Whether craft psyring can be the psycast stored in a psyring.</summary>
    public bool AllowPsyringSelfEmbed;

    /// <summary>Whether time reversal (age reversal) can target animals, de-aging them to at least one year old.</summary>
    public bool AnimalTimeReversal = true;

    /// <summary>
    ///     Whether a ceremony cancelled by mind control also costs the favor that earned the title, so it cannot be
    ///     retried.
    /// </summary>
    public bool MindControlDenyTitle = true;

    /// <summary>Whether mind control on a member of another faction is a hostile action.</summary>
    public bool MindControlHostile = true;

    /// <summary>Fraction of an eltex apparel's materials returned by recycling.</summary>
    public float RecycleYield = DefaultYield;

    /// <summary>Whether resurrect always causes resurrection psychosis, curable only by health swap.</summary>
    public bool ResurrectPsychosis = true;

    /// <summary>Fraction of an eltex weapon's eltex returned by smelting.</summary>
    public float SmeltYield = DefaultYield;

    /// <summary>Whether a colonist taming a designated animal casts word of animals when they can.</summary>
    public bool TameWithWordOfAnimals = true;

    /// <summary>Goodwill change with a faction whose animal word of animals is cast on (negative).</summary>
    public int WordOfAnimalsGoodwill = DefaultWordOfAnimalsGoodwill;

    /// <summary>Whether word of animals on another faction's animal is a hostile action.</summary>
    public bool WordOfAnimalsHostile = true;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref SmeltYield, nameof(SmeltYield), DefaultYield);
        Scribe_Values.Look(ref RecycleYield, nameof(RecycleYield), DefaultYield);
        Scribe_Values.Look(ref AllowPsyringSelfEmbed, nameof(AllowPsyringSelfEmbed));
        Scribe_Values.Look(ref ResurrectPsychosis, nameof(ResurrectPsychosis), true);
        Scribe_Values.Look(ref MindControlHostile, nameof(MindControlHostile), true);
        Scribe_Values.Look(ref MindControlDenyTitle, nameof(MindControlDenyTitle), true);
        Scribe_Values.Look(ref TameWithWordOfAnimals, nameof(TameWithWordOfAnimals), true);
        Scribe_Values.Look(ref AnimalTimeReversal, nameof(AnimalTimeReversal), true);
        Scribe_Values.Look(ref WordOfAnimalsHostile, nameof(WordOfAnimalsHostile), true);
        Scribe_Values.Look(ref WordOfAnimalsGoodwill, nameof(WordOfAnimalsGoodwill), DefaultWordOfAnimalsGoodwill);
    }

    public void Draw(Rect rect)
    {
        var listing = new Listing_Standard();
        listing.Begin(rect);

        Percent(listing, Translations.SmeltYield, ref SmeltYield);
        Percent(listing, Translations.RecycleYield, ref RecycleYield);
        listing.GapLine();
        listing.CheckboxLabeled(Translations.AllowPsyringSelfEmbed, ref AllowPsyringSelfEmbed,
                                Translations.AllowPsyringSelfEmbedTip);
        listing.CheckboxLabeled(Translations.ResurrectPsychosis, ref ResurrectPsychosis,
                                Translations.ResurrectPsychosisTip);
        listing.CheckboxLabeled(Translations.AnimalTimeReversal, ref AnimalTimeReversal,
                                Translations.AnimalTimeReversalTip);
        listing.CheckboxLabeled(Translations.MindControlHostile, ref MindControlHostile,
                                Translations.MindControlHostileTip);
        if (MindControlHostile)
            listing.CheckboxLabeled(Translations.MindControlDenyTitle, ref MindControlDenyTitle,
                                    Translations.MindControlDenyTitleTip);
        listing.CheckboxLabeled(Translations.TameWithWordOfAnimals, ref TameWithWordOfAnimals,
                                Translations.TameWithWordOfAnimalsTip);
        listing.CheckboxLabeled(Translations.WordOfAnimalsHostile, ref WordOfAnimalsHostile,
                                Translations.WordOfAnimalsHostileTip);
        if (WordOfAnimalsHostile)
        {
            listing.Label($"{Translations.WordOfAnimalsGoodwill}: {WordOfAnimalsGoodwill}");
            WordOfAnimalsGoodwill = -Mathf.RoundToInt(listing.Slider(-WordOfAnimalsGoodwill, 0f, 100f) / 5f) * 5;
        }

        listing.Gap();
        if (listing.ButtonText(Translations.ResetToDefaults))
            Reset();

        listing.End();
    }

    public void Reset()
    {
        SmeltYield = RecycleYield = DefaultYield;
        AllowPsyringSelfEmbed = false;
        ResurrectPsychosis = AnimalTimeReversal = TameWithWordOfAnimals =
            MindControlHostile = MindControlDenyTitle = WordOfAnimalsHostile = true;
        WordOfAnimalsGoodwill = DefaultWordOfAnimalsGoodwill;
    }

    /// <summary>Makes the def changes that depend on the settings; call after defs load and after the settings change.</summary>
    public void Apply() =>
        // Only resurrect + health swap may cure it while the tweak is on.
        HediffDefOf.ResurrectionPsychosis.everCurableByItem = !ResurrectPsychosis;

    private static void Percent(Listing_Standard listing, TaggedString label, ref float value)
    {
        listing.Label($"{label}: {value.ToStringPercent()}");
        value = Mathf.Round(listing.Slider(value, 0f, 1f) * 20f) / 20f;
    }
}
