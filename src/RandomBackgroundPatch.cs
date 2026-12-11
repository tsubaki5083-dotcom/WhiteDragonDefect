using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NCharacterSelectScreen), "OnLocalCharacterChangedForRandom")]
public static class RandomBackgroundPatch
{
	public static void Postfix(NCharacterSelectScreen __instance, CharacterModel characterModel)
	{
		Main.ReplaceBackground(__instance, characterModel);
	}
}
