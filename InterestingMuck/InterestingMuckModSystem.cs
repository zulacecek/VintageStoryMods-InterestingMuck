using HarmonyLib;
using Vintagestory.API.Common;

namespace InterestingMuck
{
    public class InterestingMuckModSystem : ModSystem
    {
        public override void StartPre(ICoreAPI api)
        {
            base.StartPre(api);
            var _harmony = new Harmony(Mod.Info.ModID);
            _harmony.PatchAll();
        }
    }
}
