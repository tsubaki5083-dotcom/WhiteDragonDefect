using System.Linq;
using Godot;

namespace WhiteDragonDefect;

public record CardMotion(string Card, string Style, Color Color, int Pulses, float Duration, float Reach, float Travel, float Lift, float Wing)
{
	public string Pose
	{
		get
		{
			if (In(Card, "BiasedCognition Capacitor ConsumingShadow Coolant CreativeAi Defragment EchoForm Hailstorm ImitationLearning Iteration Loop MachineLearning OneForAll SignalBoost Smokestack Spinner Storm Subroutine Thunder TrashToTreasure"))
			{
				return "power";
			}
			string result;
			switch (Style)
			{
			case "Strike":
			case "Beam":
				result = "attack";
				break;
			case "Claw":
			case "Slash":
				result = "claw";
				break;
			case "Shield":
				result = "shield";
				break;
			case "Dash":
			case "Leap":
			case "Retreat":
				result = "leap";
				break;
			case "Echo":
			case "Focus":
				result = "power";
				break;
			default:
				result = "cast";
				break;
			}
			return result;
		}
	}

	private static bool In(string card, string names)
	{
		return names.Split(' ').Contains(card);
	}

	public static CardMotion For(string card)
	{
		string style = "Focus";
		Color color = new Color("c4a2ff");
		int pulses = 1;
		float reach = 0.45f;
		float travel = 0f;
		float lift = 0f;
		float wing = 0.25f;
		float num = 0.8f;
		if (In(card, "StrikeDefect AdaptiveStrike FocusedStrike MomentumStrike RocketPunch Sunder Uproar CompileDriver GunkUp Synthesis Scrape"))
		{
			style = "Strike";
			reach = 1f;
			travel = 22f;
			num = 0.58f;
		}
		if (In(card, "Claw GoForTheEyes Feral"))
		{
			style = "Claw";
			reach = -0.8f;
			travel = 19f;
			num = 0.62f;
		}
		if (In(card, "BootSequence Buffer ChargeBattery DefendDefect GeneticAlgorithm FightThrough Compact BulkUp"))
		{
			style = "Shield";
			reach = -0.35f;
			travel = -3f;
			num = 0.78f;
		}
		if (In(card, "Chill ColdSnap Coolant Coolheaded Glacier Hailstorm Hibernate IceLance"))
		{
			style = "Frost";
			color = new Color("8ee7ff");
			reach = 0.65f;
			pulses = ((!(card == "Glacier")) ? 1 : 2);
			wing = 0.45f;
		}
		if (In(card, "BallLightning Zap LightningRod Storm Tempest TeslaCoil Thunder Voltaic"))
		{
			style = "Lightning";
			color = new Color("ffdc73");
			reach = 0.85f;
			pulses = ((!In(card, "Tempest Voltaic Storm")) ? 1 : 5);
			wing = 0.55f;
		}
		if (In(card, "ConsumingShadow Darkness Null ShadowShield"))
		{
			style = "Dark";
			color = new Color("9d61dc");
			reach = 0.25f;
			pulses = ((!(card == "ConsumingShadow")) ? 1 : 2);
		}
		if (In(card, "Fusion Ignition MeteorStrike Supercritical DoubleEnergy EnergySurge Turbo Subroutine"))
		{
			style = "Plasma";
			color = new Color("ffd477");
			reach = 0.75f;
			pulses = ((card == "MeteorStrike") ? 3 : ((!(card == "DoubleEnergy")) ? 1 : 2));
			wing = 0.65f;
		}
		if (In(card, "Glasswork Spinner Refract"))
		{
			style = "Glass";
			color = new Color("e7c9ff");
			reach = 0.6f;
			pulses = ((!(card == "Refract")) ? 1 : 2);
		}
		if (In(card, "BeamCell Hyperbeam SweepingBeam HelixDrill FlakCannon"))
		{
			style = "Beam";
			reach = 1.25f;
			travel = -4f;
			wing = 0.9f;
			num = 0.92f;
			pulses = ((!In(card, "FlakCannon HelixDrill")) ? 1 : 4);
		}
		if (In(card, "AllForOne CreativeAi MachineLearning ImitationLearning Iteration Modded Reboot Scavenge Skim TrashToTreasure WhiteNoise Overclock Hologram"))
		{
			style = "Cards";
			reach = 0.4f;
			pulses = (In(card, "Skim AllForOne Reboot Overclock") ? 4 : 2);
		}
		if (In(card, "Dualcast Quadcast MultiCast Barrage Chaos Rainbow Shatter Synchronize Capacitor Loop"))
		{
			style = "Orbit";
			reach = 0.7f;
			wing = 0.6f;
			pulses = card switch
			{
				"Rainbow" => 3, 
				"Quadcast" => 4, 
				"Dualcast" => 2, 
				_ => 5, 
			};
		}
		if (card == "Ftl")
		{
			style = "Dash";
			reach = 1f;
			travel = 42f;
			lift = 7f;
			wing = 1.1f;
			num = 0.5f;
		}
		if (card == "BoostAway")
		{
			style = "Retreat";
			reach = -0.5f;
			travel = -28f;
			lift = 15f;
			wing = 1.2f;
			num = 0.72f;
		}
		if (card == "Leap")
		{
			style = "Leap";
			reach = 0.3f;
			travel = 6f;
			lift = 48f;
			wing = 1.8f;
			num = 0.9f;
		}
		if (card == "EchoForm")
		{
			style = "Echo";
			reach = 0.45f;
			pulses = 2;
		}
		if (card == "IceLance")
		{
			style = "Lance";
		}
		if (card == "Sunder")
		{
			style = "Slash";
			reach = -1.1f;
			travel = 24f;
			num = 0.74f;
		}
		if (card == "Smokestack")
		{
			style = "Smoke";
			color = new Color("a799c4");
			reach = 0.4f;
			pulses = 6;
		}
		int num2 = card.Aggregate(0, (int value, char ch) => (value * 31 + ch) & 0xFFFF);
		num += (float)(num2 % 4) * 0.025f;
		return new CardMotion(card, style, color, pulses, num, reach, travel, lift, wing);
	}
}
