using HarmonyLib;
using IME;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;

namespace InterestingMuck
{
    [HarmonyPatch]
    internal class MuckPilePatch
    {
        [HarmonyPatch(typeof(BlockBehavior), "GetPlacedBlockName")]
        [HarmonyPrefix]
        static void BlockBehavior_GetPlacedBlockName_Prefix(BlockBehavior __instance, StringBuilder sb, IWorldAccessor world, BlockPos pos)
        {
            if (__instance.block is not BlockMuckPile muckPileBlock)
            {
                return;
            }


            string? blockCode = muckPileBlock.Code?.ToString();
            if (blockCode is null)
            {
                return;
            }

            var removeModId = blockCode.Split(':');
            var muckInfo = removeModId[1].Split('-');

            sb.Clear();

            var ore = muckInfo[3].ToLowerInvariant();
            var oreKey = $"ore-{ore}";

            var processTranslated = Lang.Get($"interestingmuck:muck-process-{muckInfo[1]}");

            if (ore == "none")
            {
                sb.AppendLine($"{processTranslated} rock muck");
                return;
            }

            var oreTranslated = Lang.Get(oreKey);
            var oreMuckPileName = $"{processTranslated} {oreTranslated} ore muck";
            sb.AppendLine(oreMuckPileName);
        }

        [HarmonyPatch(typeof(BlockEntity), "GetBlockInfo")]
        [HarmonyPrefix]
        static void BlockEntity_GetBlockInfo_Prefix(BlockEntity __instance, IPlayer forPlayer, StringBuilder dsc)
        {
            if (__instance is not BlockEntityMuckPile muckPile)
            {
                return;
            }

            if (__instance.Block is not BlockMuckPile muckPileBlock)
            {
                return;
            }

            var bestLayer = muckPile.Composition.PeekBestLayer((layer) => layer.HostRockCode is not null, null);
            if(bestLayer is null)
            {
                return;
            }

            dsc.Clear();

            var ore = bestLayer.OreCode;
            var rockCode = bestLayer.HostRockCode ?? bestLayer.OreCode;

            var rockTranslated = Lang.Get(rockCode);
            var processTranslated = Lang.Get($"interestingmuck:muck-process-{bestLayer.ProcessingVariant}");

            var totalLayers = muckPile.TotalLayers;
            dsc.AppendLine($"Variant: {processTranslated}");
            dsc.AppendLine($"Layers: {totalLayers}");
            dsc.AppendLine($"Stone: {rockTranslated}");
            if (bestLayer.HostRockCode is not null)
            {
                var oreTranslated = Lang.Get(ore);
                dsc.AppendLine($"Ore: {oreTranslated}");
            }
        }
    }
}
