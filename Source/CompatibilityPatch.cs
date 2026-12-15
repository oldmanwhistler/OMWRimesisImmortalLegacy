using System;
using System.Linq;
using System.Reflection;
using Verse;

namespace OMWRimesisXImmortalLegacy
{
    [StaticConstructorOnStartup]
    internal static class CompatibilityPatch
    {
        private const string RimesisPackage = "Font.Rimesis";
        private const string ImmortalPackage = "Sinet.ImmortalSpark";

        static CompatibilityPatch()
        {
            if (!LoadedModManager.RunningModsListForReading.Any(m => m.PackageId == RimesisPackage) ||
                !LoadedModManager.RunningModsListForReading.Any(m => m.PackageId == ImmortalPackage))
                return;

            try
            {
                var harmonyType = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType("HarmonyLib.Harmony", false)).FirstOrDefault(t => t != null);
                var harmonyMethodType = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType("HarmonyLib.HarmonyMethod", false)).FirstOrDefault(t => t != null);
                if (harmonyType == null || harmonyMethodType == null)
                {
                    Log.Warning("[Rimesis Immortal Legacy Patch] Harmony was not available; blessing integration skipped.");
                    return;
                }

                var harmony = Activator.CreateInstance(harmonyType, "oldmanwhistler.RimesisImmortalLegacyPatch");
                var patchMethod = harmonyType.GetMethod("Patch", new[] { typeof(MethodBase), harmonyMethodType, harmonyMethodType, harmonyMethodType });
                if (patchMethod == null)
                    throw new MissingMethodException("Harmony.Patch(MethodBase, HarmonyMethod, HarmonyMethod, HarmonyMethod)");

                var makePostfix = harmonyMethodType.GetConstructor(new[] { typeof(MethodInfo) });
                if (makePostfix == null)
                    throw new MissingMethodException("HarmonyMethod(MethodInfo)");

                var darkPostfix = makePostfix.Invoke(new object[] { typeof(CompatibilityPatch).GetMethod(nameof(AfterDarkProtectionAdded), BindingFlags.Static | BindingFlags.NonPublic)! });
                var darkTarget = typeof(HediffSet).GetMethod("AddDirect", BindingFlags.Instance | BindingFlags.Public);
                if (darkTarget == null)
                    throw new MissingMethodException("HediffSet.AddDirect");
                patchMethod.Invoke(harmony, new[] { darkTarget, null, darkPostfix, null });

                var brightCompType = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType("Rimesis.HediffComp_BrightLordSpirit", false)).FirstOrDefault(t => t != null);
                var brightTarget = brightCompType?.GetMethod("CompPostPostAdd", BindingFlags.Instance | BindingFlags.Public);
                if (brightTarget == null)
                    throw new MissingMethodException("Rimesis.HediffComp_BrightLordSpirit.CompPostPostAdd");
                var brightPostfix = makePostfix.Invoke(new object[] { typeof(CompatibilityPatch).GetMethod(nameof(AfterBrightSpiritRegistered), BindingFlags.Static | BindingFlags.NonPublic)! });
                patchMethod.Invoke(harmony, new[] { brightTarget, null, brightPostfix, null });

                CompatSettings.LogDebug("Installed blessing hooks: HediffSet.AddDirect for Dark protection and Rimesis Bright spirit component post-add for Bright.");
            }
            catch (Exception e)
            {
                Log.Error("[Rimesis Immortal Legacy Patch] Failed to install blessing integration: " + e);
            }
        }

        private static void AfterDarkProtectionAdded(Hediff hediff)
        {
            if (hediff?.def?.defName != "Rimesis_BodyVaporizer") return;
            GrantSpark(hediff.pawn, "Dark Archotech protection");
        }

        private static void AfterBrightSpiritRegistered(HediffComp __instance)
        {
            if (__instance?.Pawn?.health?.hediffSet == null) return;
            if (__instance.Pawn.health.hediffSet.hediffs.All(h => h.def.defName != "Rimesis_BrightLordSpiritImplant")) return;
            GrantSpark(__instance.Pawn, "Bright Archotech spirit");
        }

        internal static void GrantSpark(Pawn pawn, string source)
        {
            if (pawn?.health == null) return;
            var sparkDef = DefDatabase<HediffDef>.GetNamedSilentFail("IS_Spark");
            if (sparkDef == null || pawn.health.hediffSet.HasHediff(sparkDef)) return;
            pawn.health.AddHediff(sparkDef);
            CompatSettings.LogDebug("Granted Immortal Spark to " + pawn.LabelShort + " from " + source + ".");
        }
    }
}
