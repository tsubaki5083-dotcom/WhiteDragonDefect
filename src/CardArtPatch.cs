using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(CardModel), "PortraitPath", MethodType.Getter)]
public static class CardArtPatch
{
	public static bool Prefix(CardModel __instance, ref string __result)
	{
		// When STS2-SkinChanger is present, it discovers and manages all 91 card portraits
		// directly from WhiteDragonDefect.pck so card skins and character skins switch independently.
		if (Main.IsSkinChangerLoaded)
		{
			return true;
		}

		string name = __instance.GetType().Name;
		if (!CardPortraitCatalog.Paths.TryGetValue(name, out string? resPath))
		{
			return true;
		}

		if (!ResourceLoader.Exists(resPath))
		{
			return true;
		}

		__result = resPath;
		return false;
	}
}
