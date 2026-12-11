using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NCharacterSelectScreen), "SelectCharacter")]
public static class SelectBackgroundPatch
{
	public static void Postfix(NCharacterSelectScreen __instance, NCharacterSelectButton charSelectButton, CharacterModel characterModel)
	{
		Main.ReplaceBackground(__instance, charSelectButton.IsLocked ? null : characterModel);
	}
}
