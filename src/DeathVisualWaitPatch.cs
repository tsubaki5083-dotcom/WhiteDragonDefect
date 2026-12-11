using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.GameOverScreen;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NGameOverScreen), "AfterOverlayOpened")]
public static class DeathVisualWaitPatch
{
	public static void Postfix(NGameOverScreen __instance)
	{
		DragonPuppet dragonPuppet = Main.LocalDeathPuppet(__instance);
		if (dragonPuppet != null && !dragonPuppet.DeathEscaped)
		{
			__instance.AddChild(new DeathContinueGuard
			{
				Name = "WhiteDragonDeathVisualWait",
				Screen = __instance
			}, forceReadableName: false, Node.InternalMode.Disabled);
		}
	}
}
