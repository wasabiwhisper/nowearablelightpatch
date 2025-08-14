using HarmonyLib;
using Vintagestory.API.Common;

namespace NoWearableLightPatch
{
    public class NoWearableLightPatchModSystem : ModSystem
    {
        private static Harmony _harmony;
        private const string GlooMeClassesModId = "gloomeclasses";
        
        // Called on server and client
        public override void Start(ICoreAPI api)
        {
            if (_harmony != null) {
                return;
            }
            _harmony = new Harmony(Mod.Info.ModID);
            var original = typeof(EntityPlayer).GetProperty("LightHsv")?.GetGetMethod();
            Mod.Logger.Notification("Unpatching wearable light patch by GlooMeClasses...");
            _harmony.Unpatch(original, HarmonyPatchType.Postfix, GlooMeClassesModId);
            Mod.Logger.Notification("Done unpatching wearable light patch by GlooMeClasses!");

        }
    }
}
