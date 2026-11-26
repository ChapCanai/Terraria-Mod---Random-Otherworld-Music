using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace RandomOtherworldMusic.Common
{
    public class MusicPlayer : ModPlayer
    {
        string prevBiome = "idk";

        double intervalTimer;
        bool intervalStarted = false;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer) return; // only affect local player

            CheckBiomeChange();
            CheckRandomInterval();
        }

        private string GetBiomeSignature()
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

        void OnBiomeChange()
        {
            TryEnableOtherworldMusic();
            ResetIntervalTimer();
        }

        bool Gamble(int percent)
        {
            if (percent <= 0) return false;
            if (percent >= 100) return true;
            return Main.rand.Next(100) < percent;
        }

        void TryEnableOtherworldMusic()
        {
            var config = Config.Instance;
            if (config == null) return;
            Main.swapMusic = Gamble(config.OnBiomeChangeChance);
        }

        int GetRandomRange(int min, int max)
        {
            if (min > max) (min, max) = (max, min);
            return Main.rand.Next(min, max + 1);
        }

        void ResetIntervalTimer()
        {
            var config = Config.Instance;
            if (config == null) return;

            int min = config.MinIntervalSeconds;
            int max = config.MaxIntervalSeconds;
            intervalTimer = GetRandomRange(min, max);
        }

        void CheckRandomInterval()
        {
            var config = Config.Instance;
            if (config == null) return;

            if (!config.OnRandomInterval)
            {
                intervalStarted = false;
                return;
            }

            if (!intervalStarted)
            {
                ResetIntervalTimer();
                intervalStarted = true;
                return;
            }

            intervalTimer -= Main.gameTimeCache.ElapsedGameTime.TotalSeconds;

            if (intervalTimer <= 0)
            {
                OnRandomInterval();
                ResetIntervalTimer();
            }
        }

        void OnRandomInterval()
        {
            Main.swapMusic = !Main.swapMusic;
        }
    }
}