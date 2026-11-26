using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace RandomOtherworldMusic.Common
{
    public class MusicPlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer) return; // only affect local player
            RunSlowUpdate();
            RunRandomUpdate();
        }

        // =======================================================================================

        int slowUpdateTickTimer = 0;
        const int slowUpdateTicks = 30; // 60 ticks = 1 second

        void RunSlowUpdate()
        {
            slowUpdateTickTimer++;
            if (slowUpdateTickTimer < slowUpdateTicks) return;
            OnSlowUpdate();
            slowUpdateTickTimer = 0;
        }

        void OnSlowUpdate()
        {
            CheckBiomeChange();
        }

        // =======================================================================================

        string prevBiome = "idk";

        void CheckBiomeChange()
        {
            var config = Config.Instance;
            if (config == null) return;
            if (!config.OnBiomeChange) return;

            var curBiome = GetBiomeSignature();

            if (prevBiome != curBiome)
            {
                OnBiomeChange();
                prevBiome = curBiome;
            }
        }

        string GetBiomeSignature()
        {
            string vanilla = string.Join(",",
                Player.ZoneForest,
                Player.ZoneJungle,
                Player.ZoneSnow,
                Player.ZoneDesert,
                Player.ZoneHallow,
                Player.ZoneCorrupt,
                Player.ZoneCrimson,
                Player.ZoneBeach,
                Player.ZoneDungeon,
                Player.ZoneGlowshroom,
                Player.ZoneUnderworldHeight,
                Player.ZoneSkyHeight,
                Player.ZoneDirtLayerHeight,
                Player.ZoneRockLayerHeight
            );

            string modded = string.Join(",",
                ModContent.GetContent<ModBiome>()
                    .Where(b => b.IsBiomeActive(Player))
                    .Select(b => b.FullName)
                    .OrderBy(name => name)
            );

            return vanilla + "|" + modded;
        }

        // =======================================================================================

        void OnBiomeChange()
        {
            TryEnableOtherworldMusic();
            RestartRandomUpdate();
        }

        void TryEnableOtherworldMusic()
        {
            var config = Config.Instance;
            if (config == null) return;
            Main.swapMusic = Gamble(config.OnBiomeChangeChance);
        }

        bool Gamble(int percent)
        {
            if (percent <= 0) return false;
            if (percent >= 100) return true;
            return Main.rand.Next(100) < percent;
        }

        // =======================================================================================

        int randomUpdateTickTimer;
        bool randomUpdateStarted = false;

        void RestartRandomUpdate()
        {
            var config = Config.Instance;
            if (config == null) return;

            int min_ticks = config.MinIntervalSeconds * 60;
            int max_ticks = config.MaxIntervalSeconds * 60;
            randomUpdateTickTimer = GetRandomRange(min_ticks, max_ticks);
        }

        int GetRandomRange(int min, int max)
        {
            if (min > max) (min, max) = (max, min); // swap
            return Main.rand.Next(min, max + 1);
        }

        void RunRandomUpdate()
        {
            var config = Config.Instance;
            if (config == null) return;

            if (!config.OnRandomInterval)
            {
                randomUpdateStarted = false;
                return;
            }

            if (!randomUpdateStarted)
            {
                RestartRandomUpdate();
                randomUpdateStarted = true;
                return;
            }

            randomUpdateTickTimer--;
            if (randomUpdateTickTimer > 0) return;
            OnRandomUpdate();
            RestartRandomUpdate();
        }

        void OnRandomUpdate()
        {
            Main.swapMusic = !Main.swapMusic;
        }
    }
}