using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(NGame), "LaunchMainMenu")]
public static class ValidationLaunchPatch
{
	public static void Postfix(NGame __instance, ref Task __result)
	{
		if (OS.GetCmdlineArgs().Any((string a) => a.StartsWith("--white-dragon-")))
		{
			__result = AfterStartup(__instance, __result);
		}
	}

	private static async Task AfterStartup(NGame game, Task original)
	{
		await original;
		await game.ToSignal(game.GetTree().CreateTimer(4.0), SceneTreeTimer.SignalName.Timeout);
		try
		{
			await Validation.Run(game);
		}
		catch (Exception ex)
		{
			GD.PushError("[WhiteDragonDefect] VALIDATION FAILED: " + ex);
			game.GetTree().Quit(1);
		}
	}
}
