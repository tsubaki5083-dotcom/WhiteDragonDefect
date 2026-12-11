using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.GameOverScreen;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NGameOverScreen), "OpenSummaryScreen")]
public static class DeathSummaryWaitPatch
{
	public static bool Prefix(NGameOverScreen __instance)
	{
		DragonPuppet dragonPuppet = Main.LocalDeathPuppet(__instance);
		return dragonPuppet == null || dragonPuppet.DeathEscaped;
	}
}
