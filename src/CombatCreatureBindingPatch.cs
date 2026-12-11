using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NCreature), "_Ready")]
public static class CombatCreatureBindingPatch
{
	public static void Postfix(NCreature __instance)
	{
		if (__instance.Entity.Player?.Character is not Defect || !Main.IsBodyEnabled())
		{
			return;
		}

		DragonPuppet? puppet = __instance.Visuals.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet");
		if (puppet == null && (__instance.Visuals.HasMeta("WhiteDragonDefect") || !Main.IsSkinChangerLoaded))
		{
			puppet = Main.Attach(__instance.Visuals);
		}

		if (puppet != null)
		{
			puppet.CombatCreature = __instance.Entity;
		}
	}
}
