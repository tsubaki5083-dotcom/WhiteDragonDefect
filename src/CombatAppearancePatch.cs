using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NCreatureVisuals), "_Ready")]
public static class CombatAppearancePatch
{
	public static void Postfix(NCreatureVisuals __instance)
	{
		if (__instance.HasMeta("WhiteDragonDefect") && Main.IsBodyEnabled())
		{
			Main.Attach(__instance);
		}
	}
}
