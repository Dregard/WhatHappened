namespace Game.Boosters
{
    public static class Signals
    {
        /// <summary>Fired once when a booster becomes unlocked for the player; not fired for window opening or use.</summary>
        public struct BoosterUnlocked
        {
            public BoosterKind BoosterKind;
        }

        public struct BoosterUsed
        {
            public BoosterKind BoosterKind;
            public int LevelNumber;
            public int LevelAttempt;
            public float LevelProgress;
        }
    }
}