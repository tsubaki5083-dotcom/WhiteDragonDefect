using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Nodes.RestSite;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NRestSiteCharacter), "_Ready")]
public static class RestAppearancePatch
{
	public static void Postfix(NRestSiteCharacter __instance)
	{
		if (__instance.Player.Character is not Defect || !Main.IsBodyEnabled())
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
		List<Node2D> list = (from n in __instance.GetChildren().OfType<Node2D>()
			where n.GetClass() == "SpineSprite"
			select n).ToList();
		foreach (Node2D item in list)
		{
			item.Visible = false;
		}
		Node2D? node2D = list.FirstOrDefault();
		if (node2D == null)
		{
			return;
		}
		__instance.AddChild(new DragonPuppet
		{
			Name = "WhiteDragonPuppet",
			BasePose = "rest",
			AnchorUv = new Vector2(0.5f, 0.56f),
			Height = Main.ScenePoseHeight(node2D, "rest", 728f),
			IdleMotionScale = 0.35f,
			HiddenBody = node2D,
			Position = node2D.Position
		}, forceReadableName: false, Node.InternalMode.Disabled);
	}
}
