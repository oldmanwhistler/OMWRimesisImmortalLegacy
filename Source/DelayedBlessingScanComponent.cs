using Verse;

namespace OMWRimesisXImmortalLegacy
{
    public sealed class DelayedBlessingScanComponent : GameComponent
    {
        private const int ScanAfterTicks = 2500;
        private bool scanPending;

        public DelayedBlessingScanComponent(Game game)
        {
        }

        public override void StartedNewGame()
        {
            base.StartedNewGame();
            scanPending = true;
            CompatSettings.LogDebug("Scheduled the all-pawn blessing scan for 2,500 in-game ticks after new game start.");
        }

        public override void GameComponentTick()
        {
            base.GameComponentTick();
            if (!scanPending || Find.TickManager == null || Find.TickManager.TicksGame < ScanAfterTicks)
                return;

            // Clear first so a scan failure cannot trigger repeated work every tick.
            scanPending = false;
            CompatSettings.LogDebug("One-hour new-game mark reached; running the all-pawn blessing scan.");
            try
            {
                CompatSettings.ScanAllPawns();
            }
            catch (System.Exception ex)
            {
                Log.Error("[Rimesis Immortal Legacy Patch] Delayed blessing scan failed: " + ex);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref scanPending, "rimesisImmortalCompatScanPending", false);
        }
    }
}
