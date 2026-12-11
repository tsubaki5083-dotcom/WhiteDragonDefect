using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace WhiteDragonDefect;

[HarmonyPatch]
public static class CardAnimationPatch
{
	public static int TriggerCount { get; private set; }

	public static string? LastTriggeredCard { get; private set; }

	public static IEnumerable<MethodBase> TargetMethods()
	{
		return (from t in typeof(CardModel).Assembly.GetTypes()
			where typeof(CardModel).IsAssignableFrom(t) && Main.CardNames.Contains(t.Name)
			select AccessTools.Method(t, "OnPlay")).OfType<MethodBase>().Distinct();
	}

	public static void Prefix(CardModel __instance, CardPlay __1)
	{
		if (Main.CardNames.Contains(__instance.GetType().Name))
		{
			DragonPuppet dragonPuppet = __1.Player.Creature.GetCreatureNode()?.Visuals.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet");
			if (dragonPuppet != null)
			{
				string name = __instance.GetType().Name;
				dragonPuppet.PlayCard(name, __instance.EnergyCost.CostsX ? new int?(__1.Resources.EnergyValue) : ((int?)null));
				TriggerCount++;
				LastTriggeredCard = name;
			}
		}
	}
}
