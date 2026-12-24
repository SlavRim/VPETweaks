global using Mod = VPETweaks.Mod;
namespace VPETweaks;

public sealed class Mod : Verse.Mod
{
    public static Mod Instance { get; private set; }

    public static Settings Settings => Instance.settings ??= Instance.GetSettings<Settings>();

    private Settings? settings;

    public Mod(ModContentPack content) : base(content)
    {
        Instance = this;
        HarmonyPatcher.Apply();
        LongEventHandler.ExecuteWhenFinished(Settings.Apply);
        Log.Message($"[{BuildMetadata.ModName}] {BuildMetadata.Summary}");
    }

    public override string SettingsCategory() => "VPE Tweaks";

    public override void DoSettingsWindowContents(Rect inRect) => Settings.Draw(inRect);

    public override void WriteSettings()
    {
        base.WriteSettings();
        Settings.Apply();
    }
}
