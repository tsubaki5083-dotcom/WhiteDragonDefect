using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;

namespace WhiteDragonDefect;

[HarmonyPatch(typeof(CreatureAnimator), "SetTrigger")]
public static class AnimationTriggerPatch
{
	public static void Postfix(string trigger, MegaSprite ____spineController)
	{
		if (____spineController.BoundObject is Node node)
		{
			node.GetParent()?.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet")?.Trigger(trigger);
		}
	}
}
