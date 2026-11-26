using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace RandomOtherworldMusic.Common
{
    public class Config : ModConfig
    {
        public static Config Instance;
        public override void OnLoaded() { Instance = this; }

        public override ConfigScope Mode => ConfigScope.ClientSide;


        [Header("$Mods.RandomOtherworldMusic.Configs.Config.OnBiomeChange.Header")]
        [DefaultValue(true)]
        public bool OnBiomeChange;

        [DefaultValue(33)]
        [Range(0, 100)]
        [Slider]
        public int OnBiomeChangeChance;


        [Header("$Mods.RandomOtherworldMusic.Configs.Config.OnRandomInterval.Header")]
        [DefaultValue(true)]
        public bool OnRandomInterval;

        [DefaultValue(120)]
        public int MinIntervalSeconds;
        [DefaultValue(300)]
        public int MaxIntervalSeconds;
    }
}