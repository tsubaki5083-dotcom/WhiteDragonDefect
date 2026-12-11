using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.RestSite;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NRestSiteCharacter), "FlipX")]
public static class RestFlipPatch
{
	public static void Postfix(NRestSiteCharacter __instance)
	{
		DragonPuppet nodeOrNull = __instance.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet");
		if (nodeOrNull != null)
		{
			nodeOrNull.Scale = new Vector2(0f - nodeOrNull.Scale.X, nodeOrNull.Scale.Y);
			nodeOrNull.Position = new Vector2(0f - nodeOrNull.Position.X, nodeOrNull.Position.Y);
		}
	}
}
