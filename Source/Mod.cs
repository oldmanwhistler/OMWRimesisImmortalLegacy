using Verse;

namespace OMWRimesisXImmortalLegacy
{
    public class OMWRimesisXImmortalLegacyMod : Mod
    {
        public OMWRimesisXImmortalLegacyMod(ModContentPack content) : base(content)
        {
            GetSettings<CompatSettings>();
        }

        public override string SettingsCategory() => "RimesisImmortalLegacyPatch_SettingsCategory".Translate();

        public override void DoSettingsWindowContents(UnityEngine.Rect inRect)
        {
            GetSettings<CompatSettings>().DoWindowContents(inRect);
        }
    }
}
