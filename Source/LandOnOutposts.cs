using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Vehicles;
using Vehicles.World;
using Verse;

namespace LandOnOutposts
{
    [StaticConstructorOnStartup]
    public static class LandOnOutpostsMod
    {
        public static Type OutpostType;

        static LandOnOutpostsMod()
        {
            OutpostType = AccessTools.TypeByName("Outposts.Outpost");
            if (OutpostType == null)
            {
                Log.Error("[LandOnOutposts] Could not find Outposts.Outpost type. Is Vanilla Outposts Expanded loaded?");
                return;
            }

            new Harmony("rocket.landonoutposts").PatchAll(typeof(LandOnOutpostsMod).Assembly);
            Log.Message("[LandOnOutposts] All patches applied successfully.");
        }

        public static bool IsPlayerOutpost(WorldObject worldObject) =>
            OutpostType != null
            && OutpostType.IsInstanceOfType(worldObject)
            && worldObject.Faction == Faction.OfPlayer;

        public static bool HasPlayerOutpost(PlanetTile tile)
        {
            var worldObjects = Find.WorldObjects.AllWorldObjects;
            for (var i = 0; i < worldObjects.Count; i++)
            {
                var worldObject = worldObjects[i];
                if (worldObject.Tile == tile && IsPlayerOutpost(worldObject)) return true;
            }
            return false;
        }
    }

    /// <summary>Offers Vehicle Framework's own land-to-caravan action on player outposts, which otherwise have no arrival option.</summary>
    [HarmonyPatch(typeof(LaunchProtocol), nameof(LaunchProtocol.GetArrivalOptions))]
    public static class Patch_LaunchProtocol_GetArrivalOptions
    {
        public static void Postfix(LaunchProtocol __instance, ref IEnumerable<ArrivalOption> __result, GlobalTargetInfo target)
        {
            if (!target.IsValid || !target.Tile.Valid) return;
            if (!LandOnOutpostsMod.HasPlayerOutpost(target.Tile)) return;

            var options = new List<ArrivalOption>();
            if (__result != null) options.AddRange(__result);
            __result = options;
            if (options.Count > 0) return;

            options.Add(new ArrivalOption("Land at outpost", new ArrivalAction_LandToCaravan(__instance.Vehicle)));
        }
    }
}
