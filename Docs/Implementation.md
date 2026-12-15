# Implementation

This document describes the runtime integration implemented by the mod. The patch is activated only when both **Rimesis** (`Font.Rimesis`) and **Immortal Legacy** (`Sinet.ImmortalSpark`) are loaded.

## Blessing hooks

`CompatibilityPatch` installs Harmony postfixes using reflection. It discovers Harmony and the Rimesis component at runtime, so the integration can skip cleanly if the required mods or Harmony types are unavailable. The mod metadata loads this patch after Harmony, Rimesis, and Immortal Legacy.

- **Dark protection — `HediffSet.AddDirect`:** after a hediff is added, the postfix checks whether its def is `Rimesis_BodyVaporizer`. If so, it grants the pawn `IS_Spark`.
- **Bright blessing — `Rimesis.HediffComp_BrightLordSpirit.CompPostPostAdd`:** after the Bright spirit component's post-add callback, the postfix checks that the pawn has `Rimesis_BrightLordSpiritImplant`. If present, it grants `IS_Spark`.
- **Shared grant behavior:** `GrantSpark` does nothing for a null pawn, a pawn without health, a missing `IS_Spark` def, or a pawn that already has the hediff. Otherwise it adds the hediff. Optional debug logging records successful grants.

The Dark hook is installed on the general hediff-add method and filters by def name; unrelated hediff additions have no effect. Failures while installing either hook are logged as errors.

## All-pawn compatibility scan

The settings window offers a manual scan. It gathers pawns from all current maps and from the world-pawn collection, deduplicates them, and grants `IS_Spark` to pawns with either `Rimesis_BodyVaporizer` or `Rimesis_BrightLordSpiritImplant` who do not already have Spark. If the Spark def is unavailable, the scan reports that instead. The result is shown to the player, and optional debug logging records the grant count.

A `GameComponent` also schedules this scan 2,500 game ticks after a new game starts (approximately one in-game hour). The pending flag is saved with the game, so a save made before the threshold retains the scheduled scan. The flag is cleared before scanning to prevent repeated attempts on later ticks if a scan fails. This is a new-game-only schedule, not a delayed scan automatically added to older loaded saves.

## Settings and diagnostics

The mod settings expose a manual all-pawn scan button and a debug-logging checkbox. Debug logging is disabled by default; it covers hook installation and scan/grant diagnostics. User-facing settings messages and labels are retrieved through the mod's English translation keys.
