using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Screens.ModdingScreen;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(LocManager), nameof(LocManager.Initialize))]
public static class LocManagerInitializePatch
{
	public static void Postfix()
	{
		ModLocalization.Initialize();
	}
}

[HarmonyPatch(typeof(LocManager), nameof(LocManager.SetLanguage))]
public static class LocManagerSetLanguagePatch
{
	public static void Postfix(string language)
	{
		ModLocalization.TrySubscribeLocaleChange();
		ModLocalization.ApplyToLoadedMod(language);
	}
}

[HarmonyPatch(typeof(NModMenuRow), nameof(NModMenuRow.Create))]
public static class ModMenuRowCreatePatch
{
	public static void Prefix(Mod mod)
	{
		ModLocalization.ApplyToMod(mod);
	}
}

[HarmonyPatch(typeof(NModMenuRow), "_Ready")]
public static class ModMenuRowReadyPatch
{
	public static void Prefix(NModMenuRow __instance)
	{
		ModLocalization.ApplyToMod(__instance.Mod);
	}
}

[HarmonyPatch(typeof(NModInfoContainer), nameof(NModInfoContainer.Fill))]
public static class ModInfoContainerFillPatch
{
	public static void Prefix(Mod mod)
	{
		ModLocalization.ApplyToMod(mod);
	}

	public static void Postfix(NModInfoContainer __instance, Mod mod)
	{
		if (mod?.manifest == null ||
		    !string.Equals(mod.manifest.id, Main.ModId, System.StringComparison.OrdinalIgnoreCase))
		{
			return;
		}

		try
		{
			Godot.TextureRect? image = __instance.GetNodeOrNull<Godot.TextureRect>("ModImage");
			if (image != null && image.Texture == null)
			{
				image.Texture = Main.Texture("preview.png");
			}
		}
		catch
		{
		}
	}
}
