using StardewModdingAPI;
using HarmonyLib;
using GenericModConfigMenu;
using StardewModdingAPI.Events;

namespace TheMailInsight
{
    public class ModEntry : Mod
    {
        public ModConfig Config = new();

        public override void Entry(IModHelper helper)
        {
            Config = Helper.ReadConfig<ModConfig>();

            Helper.Events.GameLoop.GameLaunched += (_sender, _e) => OnGameLaunched(_sender, _e);

            ObjectPatches.ModInstance = this;
            ObjectPatches.ModConfig = this.Config;

            var harmony = new Harmony(this.ModManifest.UniqueID);

            harmony.Patch(
                original: typeof(StardewValley.Menus.CollectionsPage).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int) }),
                postfix: new HarmonyMethod(typeof(ObjectPatches), nameof(ObjectPatches.CollectionsPage_Constructor_postfix))
            );
        }

        private void OnGameLaunched(object? _sender, GameLaunchedEventArgs _e)
        {
            var configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is null)
            {
                return;
            }

            configMenu.Register(
                mod: this.ModManifest,
                reset: () => this.Config = new ModConfig(),
                save: () => this.Helper.WriteConfig(this.Config)
            );

            configMenu.AddNumberOption(
                mod: this.ModManifest,
                getValue: () => this.Config.MaxBodyLength,
                setValue: value => this.Config.MaxBodyLength = value,
                name: () => Helper.Translation.Get("Options_MaxBodyLength")
            );
            configMenu.AddBoolOption(
                mod: this.ModManifest,
                getValue: () => this.Config.ShowInternalID,
                setValue: value => this.Config.ShowInternalID = value,
                name: () => Helper.Translation.Get("Options_ShowInternalID")
            );
        }
    }
}