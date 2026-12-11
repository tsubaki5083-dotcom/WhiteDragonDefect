using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NMerchantCharacter), "_Ready")]
public static class ShopAppearancePatch
{
	public static void Postfix(NMerchantCharacter __instance)
	{
		if (!__instance.Name.ToString().Contains("Defect", StringComparison.OrdinalIgnoreCase) || !Main.IsBodyEnabled())
		{
			return;
		}
		if (Main.IsSkinChangerLoaded && !__instance.HasMeta("WhiteDragonDefect"))
		{
			return;
		}
		if (__instance.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet") != null)
		{
			return;
		}
		if (__instance.GetChildCount() == 0 || __instance.GetChild(0) is not Node2D child)
		{
			return;
		}
		__instance.AddChild(new DragonPuppet
		{
			Name = "WhiteDragonPuppet",
			BasePose = "shop",
			AnchorUv = new Vector2(0.54f, 0.94f),
			Height = Main.ScenePoseHeight(child, "shop", 2338.9995f),
			IdleMotionScale = 0.55f,
			HiddenBody = child,
			Position = child.Position
		}, forceReadableName: false, Node.InternalMode.Disabled);
		child.Visible = false;
	}
}
