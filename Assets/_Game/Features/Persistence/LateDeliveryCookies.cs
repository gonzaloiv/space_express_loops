using System.Collections.Generic;
using DigitalLove.Casual.Levels;
using DigitalLove.DataAccess;

namespace DigitalLove.Game.Persistence
{
    // The firm's ledger of late deliveries: one count per job, kept even though a fail costs nothing.
    public static class LateDeliveryCookies
    {
        private const string CookiePrefix = "job_late_";

        // Counts a fail only until the job is first delivered: replaying a solved job for more stars
        // is free, so its fails stay off the ledger. True when the count changed.
        public static bool Record(PlayerData playerData, string levelId)
        {
            if (string.IsNullOrEmpty(levelId)
                || playerData.HasCookie(new LevelCompleteCookie(levelId).id))
                return false;

            Cookie cookie = playerData.GetOrCreateCookie(CookieId(levelId));
            cookie.SetMetadata((ParseCount(cookie) + 1).ToString());
            return true;
        }

        public static int Count(PlayerData playerData, string levelId)
        {
            Cookie cookie = playerData.GetCookieById(CookieId(levelId));
            return cookie != null ? ParseCount(cookie) : 0;
        }

        // Fills one count per level, in the same order as MapRunCookies.ReadSolves.
        public static void Read(
            PlayerData playerData, IReadOnlyList<LevelData> levels, int[] late)
        {
            for (int i = 0; i < levels.Count && i < late.Length; i++)
            {
                LevelData level = levels[i];
                if (level == null || string.IsNullOrEmpty(level.id))
                    continue;

                late[i] = Count(playerData, level.id);
            }
        }

        private static string CookieId(string levelId) => CookiePrefix + levelId;

        private static int ParseCount(Cookie cookie) =>
            int.TryParse(cookie.metadata, out int count) ? count : 0;
    }
}
