using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace OMWRimesisXImmortalLegacy
{
    public class CompatSettings : ModSettings
    {
        public bool enableDebugLogging;

        public static bool DebugLoggingEnabled => LoadedModManager.GetMod<OMWRimesisXImmortalLegacyMod>()?.GetSettings<CompatSettings>()?.enableDebugLogging ?? false;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref enableDebugLogging, "enableDebugLogging", false);
        }

        public void DoWindowContents(UnityEngine.Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.CheckboxLabeled("RimesisImmortalLegacyPatch_DebugLogging".Translate(), ref enableDebugLogging);
            if (listing.ButtonText("RimesisImmortalLegacyPatch_ScanButton".Translate()))
                ScanAllPawns();
            listing.End();
        }

        internal static void LogDebug(string message)
        {
            if (DebugLoggingEnabled)
                Log.Message("[Rimesis Immortal Legacy Patch] " + message);
        }

        internal static void ScanAllPawns()
        {
            var spark = DefDatabase<HediffDef>.GetNamedSilentFail("IS_Spark");
            if (spark == null)
            {
                Messages.Message("RimesisImmortalLegacyPatch_MissingSpark".Translate(), MessageTypeDefOf.RejectInput, false);
                return;
            }

            var pawns = new HashSet<Pawn>();
            foreach (var map in Find.Maps)
                foreach (var pawn in map.mapPawns.AllPawns)
                    if (pawn != null) pawns.Add(pawn);

            foreach (var pawn in Find.WorldPawns.AllPawnsAliveOrDead)
                if (pawn != null) pawns.Add(pawn);

            int granted = 0;
            foreach (var pawn in pawns)
            {
                if (pawn.health?.hediffSet == null || pawn.health.hediffSet.HasHediff(spark)) continue;
                bool blessed = pawn.health.hediffSet.hediffs.Any(h =>
                    h.def.defName == "Rimesis_BodyVaporizer" ||
                    h.def.defName == "Rimesis_BrightLordSpiritImplant");
                if (!blessed) continue;
                pawn.health.AddHediff(spark);
                granted++;
            }

            LogDebug("Settings scan granted Immortal Spark to " + granted + " pawn(s).");
            Messages.Message("RimesisImmortalLegacyPatch_ScanResult".Translate(granted), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
