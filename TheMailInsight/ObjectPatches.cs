using StardewModdingAPI;
using StardewValley;

namespace TheMailInsight
{
    internal class ObjectPatches
    {
        // initialized by ModEntry.cs
        public static ModEntry ModInstance;
        public static ModConfig ModConfig;

        // can't alter CollectionsPage.hoverText directly because it's private, instead adjust its source data ahead of time
        public static void CollectionsPage_Constructor_postfix(int x, int y, int width, int height, StardewValley.Menus.CollectionsPage __instance)
        {
            var dictionary = DataLoader.Mail(Game1.content);
            foreach (var textureComponentPage in __instance.collections[StardewValley.Menus.CollectionsPage.lettersTab])
            {
                foreach (var textureComponent in textureComponentPage)
                {
                    if (ModInstance.Monitor.IsVerbose)
                    {
                        ModInstance.Monitor.Log($"Original data = {textureComponent.name}", LogLevel.Trace);
                    }

                    var positionOfFirstSpace = textureComponent.name.IndexOf(' ');
                    var positionOfSecondSpace = textureComponent.name.IndexOf(' ', positionOfFirstSpace + 1);
                    var letterId = textureComponent.name.Substring(0, positionOfFirstSpace);
                    var letterName = textureComponent.name.Substring(positionOfSecondSpace + 1);

                    var letterText = dictionary[letterId].Split("[#]")[0]; // text = "<body>[#]<name>"
                    letterText = letterText.Split("%")[0]; // "%" is used for various actions, omit those to ensure the parser doesn't trigger them
                    letterText = letterText.Replace("@", Game1.player.Name);
                    letterText = letterText.Replace("^", " "); // "^" = line break
                    letterText = Dialogue.applyGenderSwitch(Game1.player.Gender, letterText, altTokenOnly: true);
                    if (letterText.Length > ModConfig.MaxBodyLength)
                    {
                        letterText = letterText.Substring(0, ModConfig.MaxBodyLength) + "...";
                    }
                    
                    // base game value is "<ID> true <name>"
                    textureComponent.name = $"{letterId} true {letterName} "
                        + (ModConfig.ShowInternalID ? $"({letterId}) " : "")
                        + $"- {letterText}";


                    if (ModInstance.Monitor.IsVerbose)
                    {
                        ModInstance.Monitor.Log($"Adjusted data = {textureComponent.name}", LogLevel.Trace);
                    }
                }
            }
        }
    }
}
