using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(CharacterModel), "CreateVisuals")]
public static class MarkVisualsPatch
{
	public static void Postfix(CharacterModel __instance, NCreatureVisuals __result)
	{
		if (__instance is Defect && Main.IsBodyEnabled())
		{
			__result.SetMeta("WhiteDragonDefect", true);
		}
	}
}
