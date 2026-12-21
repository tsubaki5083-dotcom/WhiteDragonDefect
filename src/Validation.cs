using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.GameOverScreen;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Nodes.Screens.ModdingScreen;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.ValueProps;

namespace WhiteDragonDefect;

public static class Validation
{
	private sealed record ImageDelta(string Name, int PixelCount, int ChangedPixels, double ChangedRatio, double MeanAbsoluteChannelDelta, int NonBlackPixels, double NonBlackRatio);

	private static string Option(string key, string fallback)
	{
		return OS.GetCmdlineArgs().FirstOrDefault((string a) => a.StartsWith(key + "="))?.Substring(key.Length + 1) ?? fallback;
	}

	public static async Task Run(NGame game)
	{
		string directory = Option("--white-dragon-out", Path.Combine(Main.DirectoryPath, "validation"));
		Directory.CreateDirectory(directory);
		Defect defect = ModelDb.Character<Defect>();
		List<CardModel> cards = defect.CardPool.AllCards.ToList();
		if (OS.GetCmdlineArgs().Contains("--white-dragon-export"))
		{
			string text = Path.Combine(directory, "original-cards");
			Directory.CreateDirectory(text);
			foreach (CardModel item in cards)
			{
				using Image image = ReadTexture(ResourceLoader.Load<Texture2D>(item.PortraitPath, null, ResourceLoader.CacheMode.Reuse));
				if (image.IsEmpty())
				{
					throw new IOException("Empty original card texture: " + item.Id);
				}
				Error error = image.SavePng(Path.Combine(text, item.GetType().Name + ".png"));
				if (error != Error.Ok)
				{
					throw new IOException("Original export " + item.Id?.ToString() + ": " + error);
				}
			}
			GD.Print($"[WhiteDragonDefect] EXPORTED {cards.Count} ORIGINAL CARD PORTRAITS to {text}");
			game.GetTree().Quit();
			return;
		}
		game.GetWindow().Size = new Vector2I(1280, 720);
		if (OS.GetCmdlineArgs().Contains("--white-dragon-loc-test"))
		{
			await Pause(game, 0.3);
			await ValidateLocalization(game, directory);
			GD.Print("[WhiteDragonDefect] LOCALIZATION VALIDATION PASSED");
			game.GetTree().Quit();
			return;
		}
		if (OS.GetCmdlineArgs().Contains("--white-dragon-selection-only") || OS.GetCmdlineArgs().Contains("--white-dragon-selection-video"))
		{
			await Pause(game, 0.3);
			await ValidateDynamicSelection(game, await PrepareSelectionScreen(game, directory), directory);
			GD.Print("[WhiteDragonDefect] SELECTION BACKGROUND VALIDATION PASSED");
			game.GetTree().Quit();
			return;
		}
		if (!cards.All((CardModel c) => Main.CardNames.Contains(c.GetType().Name)))
		{
			throw new Exception("Missing Defect card illustrations");
		}
		foreach (string item2 in new string[4] { "rest", "shop", "tired", "hit" }.Concat(Main.DeathPoseNames))
		{
			Texture2D texture2D = Main.Texture("assets/poses/" + item2 + ".png");
			if (texture2D.GetWidth() <= 0 || texture2D.GetHeight() <= 0)
			{
				throw new Exception("Scene pose resource failed to load: " + item2);
			}
		}
		await Pause(game, 0.3);
		CanvasLayer layer = new CanvasLayer
		{
			Layer = 125
		};
		game.AddChild(layer, forceReadableName: false, Node.InternalMode.Disabled);
		Control stage = new Control
		{
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		layer.AddChild(stage, forceReadableName: false, Node.InternalMode.Disabled);
		stage.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect, Control.LayoutPresetMode.Minsize);
		ColorRect colorRect = new ColorRect
		{
			Color = new Color(0.075f, 0.06f, 0.12f),
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		stage.AddChild(colorRect, forceReadableName: false, Node.InternalMode.Disabled);
		colorRect.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect, Control.LayoutPresetMode.Minsize);
		Label label = new Label
		{
			Text = "GPT Dragon / Engine validation",
			Position = new Vector2(45f, 35f),
			Modulate = new Color(0.85f, 0.77f, 1f)
		};
		label.AddThemeFontSizeOverride("font_size", 32);
		stage.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		Player player = Player.CreateForNewRun(defect, SaveManager.Instance.GenerateUnlockStateFromProgress(), 0uL);
		NCreatureVisuals visuals = defect.CreateVisuals();
		visuals.Position = new Vector2(290f, 660f);
		stage.AddChild(visuals, forceReadableName: false, Node.InternalMode.Disabled);
		await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
		DragonPuppet puppet = visuals.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet") ?? throw new Exception("Combat replacement did not attach");
		if (visuals.Body.Visible)
		{
			throw new Exception("Robot body still visible");
		}
		bool robotHidden = !visuals.Body.Visible;
		if (visuals.SpineBody == null)
		{
			throw new Exception("Original Spine timing controller missing");
		}
		CreatureAnimator animator = defect.GenerateAnimator(visuals.SpineBody, player.Creature);
		animator.SetTrigger("Attack");
		if (puppet.CurrentTrigger != "Attack")
		{
			throw new Exception("Native animation trigger did not reach puppet");
		}
		string[] source = new string[8] { "StrikeDefect", "DefendDefect", "Zap", "Dualcast", "Glacier", "Darkness", "Claw", "Hyperbeam" };
		int num = 0;
		foreach (string name in source.Where(Main.CardNames.Contains))
		{
			CardModel cardModel = cards.First((CardModel c) => c.GetType().Name == name).ToMutable();
			cardModel.Owner = player;
			NCard nCard = NCard.Create(cardModel);
			stage.AddChild(nCard, forceReadableName: false, Node.InternalMode.Disabled);
			nCard.Position = new Vector2(660 + num % 4 * 295, 350 + num / 4 * 400);
			nCard.Scale = Vector2.One * 0.62f;
			nCard.UpdateVisuals(PileType.None, CardPreviewMode.Normal);
			num++;
		}
		foreach (string cardName in Main.CardNames)
		{
			Main.Texture("assets/cards/" + cardName + ".png");
		}
		await Pause(game, 0.3);
		await Capture(game, Path.Combine(directory, "engine-combat-and-cards.png"));
		animator.SetTrigger("PowerUp");
		await Pause(game, 0.18);
		AssertPowerActive(puppet, "Native PowerUp");
		float firstPowerAmount = puppet.CurrentPowerAmount;
		await Capture(game, Path.Combine(directory, "engine-power-1.png"));
		await Pause(game, 0.13);
		AssertPowerActive(puppet, "Native PowerUp strengthening");
		if (puppet.CurrentPowerAmount <= firstPowerAmount)
		{
			throw new Exception("Native PowerUp horn energy did not grow");
		}
		await Capture(game, Path.Combine(directory, "engine-power-2.png"));
		await Pause(game, 0.8);
		if (puppet.CurrentPowerAmount > 0.001f || puppet.PowerAuraVisible || puppet.CurrentPose != "idle")
		{
			throw new Exception("Native PowerUp did not clear its horn aura and return to idle");
		}
		GD.Print("[WhiteDragonDefect] NATIVE POWER WING AND HORN EFFECT PASSED");
		animator.SetTrigger("Hit");
		if (puppet.CurrentTrigger != "Hit")
		{
			throw new Exception("Hit trigger did not reach puppet");
		}
		await Pause(game, 0.18);
		if (puppet.CurrentPose != "hit")
		{
			throw new Exception("Native Hit did not activate the independent hurt pose");
		}
		await Capture(game, Path.Combine(directory, "engine-hit.png"));
		if (OS.GetCmdlineArgs().Contains("--white-dragon-hit-video"))
		{
			string hitFrames = Path.Combine(directory, "hit_video_frames");
			Directory.CreateDirectory(hitFrames);
			puppet.SetProcess(enable: false);
			for (int frame = 0; frame < 36; frame++)
			{
				puppet.PreviewHitFrame((float)frame / 24f, (double)frame / 24.0);
				await Capture(game, Path.Combine(hitFrames, $"f{frame:D4}.png"));
			}
			puppet.SetProcess(enable: true);
		}
		await Pause(game, 0.85);
		if (puppet.CurrentPose != "idle" || puppet.CurrentTrigger != "Idle")
		{
			throw new Exception("Native Hit did not recover to healthy idle");
		}
		animator.SetTrigger("Dead");
		await ValidateDeathSequence(game, puppet, directory, "engine-death");
		animator.SetTrigger("Hit");
		await Pause(game, 0.03);
		if (puppet.CurrentTrigger != "Dead" || !puppet.DeathEscaped)
		{
			throw new Exception("Native Hit overrode the completed death escape");
		}
		if (OS.GetCmdlineArgs().Contains("--white-dragon-video"))
		{
			string hitFrames = Path.Combine(directory, "death_video_frames");
			Directory.CreateDirectory(hitFrames);
			puppet.SetProcess(enable: false);
			for (int frame = 0; frame < 72; frame++)
			{
				puppet.PreviewDeathFrame((float)frame / 24f, (double)frame / 24.0);
				await Capture(game, Path.Combine(hitFrames, $"f{frame:D4}.png"));
			}
			puppet.SetProcess(enable: true);
		}
		layer.QueueFree();
		await Pause(game, 0.1);
		CanvasLayer gallery = new CanvasLayer
		{
			Layer = 126
		};
		game.AddChild(gallery, forceReadableName: false, Node.InternalMode.Disabled);
		ColorRect node = new ColorRect
		{
			Color = new Color(0.055f, 0.04f, 0.095f),
			Size = new Vector2(1920f, 1080f)
		};
		gallery.AddChild(node, forceReadableName: false, Node.InternalMode.Disabled);
		Label label2 = new Label
		{
			Text = "GPT Dragon / Card action poses",
			Position = new Vector2(55f, 28f)
		};
		label2.AddThemeFontSizeOverride("font_size", 34);
		gallery.AddChild(label2, forceReadableName: false, Node.InternalMode.Disabled);
		string[] actions = new string[6] { "StrikeDefect", "Claw", "DefendDefect", "Zap", "BiasedCognition", "Leap" };
		List<DragonPuppet> actionPuppets = new List<DragonPuppet>();
		for (int num2 = 0; num2 < actions.Length; num2++)
		{
			DragonPuppet dragonPuppet = new DragonPuppet
			{
				Height = 370f,
				Position = new Vector2(280 + num2 % 3 * 615, 470 + num2 / 3 * 490)
			};
			gallery.AddChild(dragonPuppet, forceReadableName: false, Node.InternalMode.Disabled);
			dragonPuppet.PlayCard(actions[num2]);
			actionPuppets.Add(dragonPuppet);
			Label label3 = new Label
			{
				Text = actions[num2] + " / " + CardMotion.For(actions[num2]).Style,
				Position = dragonPuppet.Position + new Vector2(-180f, 15f)
			};
			label3.AddThemeFontSizeOverride("font_size", 24);
			gallery.AddChild(label3, forceReadableName: false, Node.InternalMode.Disabled);
		}
		await Pause(game, 0.24);
		for (int num3 = 0; num3 < actions.Length; num3++)
		{
			if (actionPuppets[num3].CurrentPose != CardMotion.For(actions[num3]).Pose)
			{
				throw new Exception("Action pose did not activate: " + actions[num3]);
			}
		}
		await Capture(game, Path.Combine(directory, "engine-action-poses.png"));
		await Pause(game, 0.1);
		await Capture(game, Path.Combine(directory, "engine-action-poses-2.png"));
		if (OS.GetCmdlineArgs().Contains("--white-dragon-video"))
		{
			string hitFrames = Path.Combine(directory, "video_frames");
			Directory.CreateDirectory(hitFrames);
			foreach (DragonPuppet item3 in actionPuppets)
			{
				item3.SetProcess(enable: false);
			}
			for (int frame = 0; frame < 160; frame++)
			{
				for (int num4 = 0; num4 < actions.Length; num4++)
				{
					actionPuppets[num4].PreviewFrame(actions[num4], (float)(frame % 32) / 22f, (double)frame / 24.0);
				}
				await Capture(game, Path.Combine(hitFrames, $"f{frame:D4}.png"));
			}
		}
		gallery.QueueFree();
		await Pause(game, 0.1);
		CanvasLayer menuLayer = new CanvasLayer
		{
			Layer = 125
		};
		game.AddChild(menuLayer, forceReadableName: false, Node.InternalMode.Disabled);
		DragonSelectionBackground dragonSelectionBackground = new DragonSelectionBackground();
		menuLayer.AddChild(dragonSelectionBackground, forceReadableName: false, Node.InternalMode.Disabled);
		dragonSelectionBackground.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect, Control.LayoutPresetMode.Minsize);
		await Pause(game, 0.3);
		await Capture(game, Path.Combine(directory, "engine-selection-1.png"));
		await Capture(game, Path.Combine(directory, "engine-selection.jpg"));
		await Pause(game, 1.0);
		await Capture(game, Path.Combine(directory, "engine-selection-2.png"));
		menuLayer.QueueFree();
		await Pause(game, 0.1);
		bool smoke = OS.GetCmdlineArgs().Contains("--white-dragon-smoke");
		if (smoke)
		{
			await Smoke(game, directory);
		}
		using (Image image2 = Image.LoadFromFile(Path.Combine(Main.DirectoryPath, "assets/dragon_idle.png")))
		{
			image2.Resize(512, 768, Image.Interpolation.Lanczos);
			image2.SavePng(Path.Combine(directory, "image.png"));
		}
		var array = (from card in cards
			select CardMotion.For(card.GetType().Name) into motion
			select new
			{
				card = motion.Card,
				effect = motion.Style,
				pose = motion.Pose,
				duration = motion.Duration,
				pulsePreset = motion.Pulses,
				color = motion.Color.ToHtml(includeAlpha: false)
			}).ToArray();
		File.WriteAllText(Path.Combine(directory, "animation_profiles.json"), JsonSerializer.Serialize(array, new JsonSerializerOptions
		{
			WriteIndented = true
		}));
		File.WriteAllText(Path.Combine(directory, "report.json"), JsonSerializer.Serialize(new
		{
			result = "passed",
			game = "v0.111.0",
			poolCards = cards.Count,
			replacementCards = Main.CardNames.Count,
			animationProfiles = array.Length,
			poseAssets = 6,
			scenePoseAssets = 2,
			fatiguePoseAssets = 1,
			hitPoseAssets = 1,
			deathPoseAssets = Main.DeathPoseNames.Length,
			deathSequenceDuration = 2.35f,
			nativeAnimationTriggers = true,
			hiddenRobot = robotHidden,
			selectionAnimated = true,
			isolatedSelectionBackgroundValidated = smoke,
			powerEffectsValidated = true,
			nativeHitPoseValidated = true,
			actualHealthyHitValidated = smoke,
			actualLowHealthHitValidated = smoke,
			deathPriorityOverHitValidated = true,
			deathSequenceValidated = true,
			actualPlayerDeathValidated = smoke,
			actualSelectionAndBattleSmoke = smoke,
			persistentRestAndShopPoses = smoke,
			restMirrorValidated = smoke,
			lowHealthPoseValidated = smoke,
			restoredHealthyPose = smoke,
			selectedPortraitHighlightValidated = smoke,
			cardHookTriggers = CardAnimationPatch.TriggerCount,
			steam = "disabled for validation"
		}, new JsonSerializerOptions
		{
			WriteIndented = true
		}));
		GD.Print("[WhiteDragonDefect] VALIDATION PASSED");
		game.GetTree().Quit();
	}

	private static async Task Smoke(NGame game, string directory)
	{
		Defect defect = ModelDb.Character<Defect>();
		await ValidateLocalization(game, directory);
		await ValidateDynamicSelection(game, await PrepareSelectionScreen(game, directory), directory);
		RunState run = await game.StartNewSingleplayerRun(defect, shouldSave: false, new ActModel[3]
		{
			ModelDb.Act<Overgrowth>(),
			ModelDb.Act<Hive>(),
			ModelDb.Act<Glory>()
		}, Array.Empty<ModifierModel>(), "GPTDRAGONTEST", GameMode.Standard);
		await RunManager.Instance.EnterRoomDebug(RoomType.Monster, MapPointType.Unassigned, ModelDb.Encounter<CultistsNormal>().ToMutable(), showTransition: false);
		for (int attempt = 0; attempt < 100; attempt++)
		{
			if (CombatManager.Instance.IsInProgress)
			{
				break;
			}
			await Pause(game, 0.1);
		}
		if (!CombatManager.Instance.IsInProgress)
		{
			throw new Exception("Test combat did not start");
		}
		Player player = run.Players[0];
		for (int attempt = 0; attempt < 200; attempt++)
		{
			PlayerCombatState? playerCombatState = player.PlayerCombatState;
			if (playerCombatState != null && playerCombatState.Phase == PlayerTurnPhase.Play)
			{
				break;
			}
			await Pause(game, 0.1);
		}
		PlayerCombatState? playerCombatState2 = player.PlayerCombatState;
		if (playerCombatState2 == null || playerCombatState2.Phase != PlayerTurnPhase.Play)
		{
			throw new Exception("Player play phase did not start");
		}
		NCreature nCreature = player.Creature.GetCreatureNode() ?? throw new Exception("Actual combat creature missing");
		DragonPuppet puppet = nCreature.Visuals.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet") ?? throw new Exception("Actual combat puppet missing");
		if (nCreature.Visuals.Body.Visible)
		{
			throw new Exception("Actual combat robot visible");
		}
		if (puppet.CombatCreature != player.Creature)
		{
			throw new Exception("Combat HP model did not bind to puppet");
		}
		await Pause(game, 0.5);
		await Capture(game, Path.Combine(directory, "game-battle.png"));
		int originalHp = player.Creature.CurrentHp;
		await ValidateActualHit(game, player, puppet, directory, "healthy", "idle");
		await CreatureCmd.SetCurrentHp(player.Creature, Math.Max(1, (int)Math.Floor((decimal)player.Creature.MaxHp * 0.25m)));
		await Pause(game, 0.2);
		if (!puppet.IsTired || puppet.CurrentBasePose != "tired" || puppet.CurrentPose != "tired")
		{
			throw new Exception("Low HP did not activate the tired combat pose");
		}
		await Capture(game, Path.Combine(directory, "game-low-hp.png"));
		GD.Print("[WhiteDragonDefect] LOW HEALTH POSE PASSED");
		await ValidateActualHit(game, player, puppet, directory, "low-hp", "tired");
		string[] array = new string[7] { "StrikeDefect", "Claw", "DefendDefect", "Zap", "BiasedCognition", "Leap", "MultiCast" };
		foreach (string name in array)
		{
			CardModel cardModel = player.Creature.CombatState.CreateCard(defect.CardPool.AllCards.First((CardModel c) => c.GetType().Name == name), player);
			Creature target = ((cardModel.TargetType == TargetType.AnyEnemy) ? player.Creature.CombatState.HittableEnemies.First() : null);
			int before = CardAnimationPatch.TriggerCount;
			Task play = CardCmd.AutoPlay(new ThrowingPlayerChoiceContext(), cardModel, target, AutoPlayType.Default, skipXCapture: false, skipCardPileVisuals: true);
			for (int attempt2 = 0; attempt2 < 60; attempt2++)
			{
				if (CardAnimationPatch.TriggerCount != before)
				{
					break;
				}
				if (play.IsCompleted)
				{
					break;
				}
				await Pause(game, 0.05);
			}
			if (play.IsFaulted)
			{
				await play;
			}
			if (CardAnimationPatch.TriggerCount <= before || CardAnimationPatch.LastTriggeredCard != name)
			{
				throw new Exception("Card OnPlay hook did not animate in actual combat: " + name);
			}
			await Pause(game, 0.18);
			if (name == "BiasedCognition")
			{
				AssertPowerActive(puppet, "Actual BiasedCognition");
				await Capture(game, Path.Combine(directory, "game-power.png"));
			}
			await Capture(game, Path.Combine(directory, "game-action-" + name + ".png"));
			await play;
			GD.Print("[WhiteDragonDefect] ACTUAL CARD HOOK PASSED: " + name);
		}
		await Pause(game, 1.05);
		if (puppet.CurrentPose != "tired" || puppet.CurrentBasePose != "tired")
		{
			throw new Exception("Card action did not return to tired pose at low HP");
		}
		if (puppet.CurrentPowerAmount > 0.001f || puppet.PowerAuraVisible)
		{
			throw new Exception("Actual power card did not clear its horn aura after ending");
		}
		await CreatureCmd.Heal(player.Creature, originalHp - player.Creature.CurrentHp);
		await Pause(game, 0.5);
		if (puppet.IsTired || puppet.CurrentBasePose != "idle" || puppet.CurrentPose != "idle")
		{
			throw new Exception("Healing did not restore healthy standing pose");
		}
		await Capture(game, Path.Combine(directory, "game-recovered.png"));
		GD.Print("[WhiteDragonDefect] HEALTHY POSE RESTORED AFTER CARD ACTIONS AND HEALING");
		await RunManager.Instance.EnterRoomDebug(RoomType.Shop, MapPointType.Unassigned, null, showTransition: false);
		await Pause(game, 0.6);
		DragonPuppet node = (Descendants(game).OfType<NMerchantCharacter>().FirstOrDefault((NMerchantCharacter n) => n.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet") != null) ?? throw new Exception("Shop skin did not attach")).GetNode<DragonPuppet>("WhiteDragonPuppet");
		if (node.BasePose != "shop" || node.CurrentPose != "shop" || node.BaseTexturePath != "assets/poses/shop.png")
		{
			throw new Exception("Shop thinking pose did not remain active");
		}
		if (node.HiddenBody == null || node.HiddenBody.Visible || node.Position != node.HiddenBody.Position)
		{
			throw new Exception("Shop pose did not retain native anchor");
		}
		GD.Print($"[WhiteDragonDefect] SHOP BASE POSE PASSED: height={node.Height:F2} anchorUv={node.AnchorUv} position={node.Position}");
		await Capture(game, Path.Combine(directory, "game-shop.png"));
		await RunManager.Instance.EnterRoomDebug(RoomType.RestSite, MapPointType.Unassigned, null, showTransition: false);
		await Pause(game, 0.6);
		NRestSiteCharacter rest = Descendants(game).OfType<NRestSiteCharacter>().FirstOrDefault((NRestSiteCharacter n) => n.Player.Character is Defect) ?? throw new Exception("Rest character missing");
		DragonPuppet restPuppet = rest.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet") ?? throw new Exception("Rest skin did not attach");
		if (restPuppet.BasePose != "rest" || restPuppet.CurrentPose != "rest" || restPuppet.BaseTexturePath != "assets/poses/rest.png")
		{
			throw new Exception("Rest seated pose did not activate");
		}
		if (restPuppet.HiddenBody == null || restPuppet.HiddenBody.Visible || restPuppet.Position != restPuppet.HiddenBody.Position)
		{
			throw new Exception("Rest pose did not retain native seat anchor");
		}
		GD.Print($"[WhiteDragonDefect] REST BASE POSE PASSED: height={restPuppet.Height:F2} anchorUv={restPuppet.AnchorUv} position={restPuppet.Position}");
		await Capture(game, Path.Combine(directory, "game-rest.png"));
		await Pause(game, 1.2);
		if (restPuppet.CurrentPose != "rest")
		{
			throw new Exception("Rest pose reverted to standing");
		}
		await Capture(game, Path.Combine(directory, "game-rest-2.png"));
		float beforeFlip = restPuppet.Scale.X;
		Vector2 beforeFlipPosition = restPuppet.Position;
		rest.FlipX();
		if (restPuppet.Scale.X != 0f - beforeFlip || restPuppet.Position.X != 0f - beforeFlipPosition.X)
		{
			throw new Exception("Rest mirror did not reach seated puppet and anchor");
		}
		await Pause(game, 0.2);
		if (restPuppet.CurrentPose != "rest")
		{
			throw new Exception("Mirrored rest pose reverted to standing");
		}
		await Capture(game, Path.Combine(directory, "game-rest-flipped.png"));
		rest.FlipX();
		if (restPuppet.Scale.X != beforeFlip || restPuppet.Position != beforeFlipPosition)
		{
			throw new Exception("Rest mirror did not restore seated pose");
		}
		GD.Print("[WhiteDragonDefect] REST SEATED POSE AND MIRROR PASSED");
		await RunManager.Instance.EnterRoomDebug(RoomType.Monster, MapPointType.Unassigned, ModelDb.Encounter<CultistsNormal>().ToMutable(), showTransition: false);
		for (int attempt = 0; attempt < 100; attempt++)
		{
			if (CombatManager.Instance.IsInProgress)
			{
				break;
			}
			await Pause(game, 0.1);
		}
		if (!CombatManager.Instance.IsInProgress)
		{
			throw new Exception("Death test combat did not start");
		}
		for (int attempt = 0; attempt < 200; attempt++)
		{
			PlayerCombatState? playerCombatState3 = player.PlayerCombatState;
			if (playerCombatState3 != null && playerCombatState3.Phase == PlayerTurnPhase.Play)
			{
				break;
			}
			await Pause(game, 0.1);
		}
		PlayerCombatState? playerCombatState4 = player.PlayerCombatState;
		if (playerCombatState4 == null || playerCombatState4.Phase != PlayerTurnPhase.Play)
		{
			throw new Exception("Death test player phase did not start");
		}
		NCreature deathCreatureNode = player.Creature.GetCreatureNode() ?? throw new Exception("Death test native creature missing");
		DragonPuppet deathPuppet = deathCreatureNode.Visuals.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet") ?? throw new Exception("Death test puppet missing");
		if (deathPuppet.CombatCreature != player.Creature)
		{
			throw new Exception("Death test creature binding missing");
		}
		await Pause(game, 0.25);
		Task defeat = CreatureCmd.Kill(player.Creature);
		for (int attempt = 0; attempt < 100; attempt++)
		{
			if (!(deathPuppet.CurrentTrigger != "Dead"))
			{
				break;
			}
			if (defeat.IsFaulted)
			{
				await defeat;
			}
			await Pause(game, 0.02);
		}
		if (!player.Creature.IsDead || deathPuppet.CurrentTrigger != "Dead")
		{
			throw new Exception("Native player Kill did not activate the death animation");
		}
		await ValidateDeathSequence(game, deathPuppet, directory, "game-death");
		await defeat;
		if (!player.Creature.IsDead || deathPuppet.CurrentTrigger != "Dead" || !deathPuppet.DeathEscaped)
		{
			throw new Exception("Native defeat reset the escaped character or revived it");
		}
		deathCreatureNode.SetAnimationTrigger("Hit");
		await Pause(game, 0.03);
		if (deathPuppet.CurrentTrigger != "Dead" || !deathPuppet.DeathEscaped)
		{
			throw new Exception("Native hurt callback overrode player death");
		}
		GD.Print("[WhiteDragonDefect] ACTUAL PLAYER DEATH STOMP POINT AND LEFT ESCAPE PASSED");
		GD.Print("[WhiteDragonDefect] ACTUAL SCENE SMOKE PASSED");
	}

	private static async Task ValidateActualHit(NGame game, Player player, DragonPuppet puppet, string directory, string name, string expectedBase)
	{
		int beforeHp = player.Creature.CurrentHp;
		Creature dealer = player.Creature.CombatState.HittableEnemies.First((Creature c) => c.IsAlive);
		Task damage = CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), player.Creature, 1m, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, dealer);
		for (int attempt = 0; attempt < 100; attempt++)
		{
			if (!(puppet.CurrentTrigger != "Hit"))
			{
				break;
			}
			if (damage.IsCompleted)
			{
				break;
			}
			await Pause(game, 0.01);
		}
		if (damage.IsFaulted)
		{
			await damage;
		}
		if (puppet.CurrentTrigger != "Hit")
		{
			throw new Exception("Actual " + name + " damage did not trigger native Hit");
		}
		await Pause(game, 0.12);
		if (puppet.CurrentPose != "hit" || puppet.CurrentPowerAmount > 0.001f || puppet.PowerAuraVisible)
		{
			throw new Exception("Actual " + name + " Hit did not show the independent hurt pose with effects cleared");
		}
		await Capture(game, Path.Combine(directory, "game-hit-" + name + ".png"));
		await damage;
		await Pause(game, 0.85);
		if (player.Creature.CurrentHp >= beforeHp || !player.Creature.IsAlive || puppet.CurrentTrigger != "Idle" || puppet.CurrentPose != expectedBase || puppet.CurrentBasePose != expectedBase)
		{
			throw new Exception("Actual " + name + " Hit did not apply damage and return to " + expectedBase);
		}
		await Capture(game, Path.Combine(directory, "game-hit-" + name + "-recovered.png"));
		GD.Print("[WhiteDragonDefect] ACTUAL HIT POSE AND RECOVERY PASSED: " + name + " -> " + expectedBase);
	}

	private static async Task<NCharacterSelectScreen> PrepareSelectionScreen(NGame game, string directory)
	{
		SaveManager.Instance.SetFtuesEnabled(enabled: false);
		NMainMenuSubmenuStack submenuStack = game.MainMenu.SubmenuStack;
		NCharacterSelectScreen screen = submenuStack.GetSubmenuType<NCharacterSelectScreen>();
		screen.InitializeSingleplayer();
		submenuStack.Push(screen);
		await Pause(game, 0.4);
		List<NCharacterSelectButton> buttons = screen.GetNode<Control>("CharSelectButtons/ButtonContainer").GetChildren().OfType<NCharacterSelectButton>()
			.ToList();
		foreach (NCharacterSelectButton item in buttons)
		{
			item.DebugUnlock();
		}
		NCharacterSelectButton defectButton = buttons.First((NCharacterSelectButton b) => b.Character is Defect);
		defectButton.Select();
		await Pause(game, 0.8);
		AssertSelectedPortrait(defectButton);
		if (screen.GetNodeOrNull<DragonSelectionBackground>("WhiteDragonSelection") == null)
		{
			throw new Exception("Actual character selection did not replace background");
		}
		await Capture(game, Path.Combine(directory, "game-character-selection.png"));
		await Capture(game, Path.Combine(directory, "game-character-selection.jpg"));
		NCharacterSelectButton nCharacterSelectButton = buttons.First((NCharacterSelectButton b) => b.Character is Ironclad);
		nCharacterSelectButton.Select();
		if (!nCharacterSelectButton.IsSelected || defectButton.IsSelected)
		{
			throw new Exception("Actual selection did not switch to Ironclad");
		}
		if (screen.GetNodeOrNull("WhiteDragonSelection") != null)
		{
			throw new Exception("Dragon background leaked into another character");
		}
		defectButton.Select();
		AssertSelectedPortrait(defectButton);
		if (screen.GetNodeOrNull<DragonSelectionBackground>("WhiteDragonSelection") == null)
		{
			throw new Exception("Selecting Defect again did not restore background");
		}
		await Pause(game, 0.25);
		return screen;
	}

	private static void AssertSelectedPortrait(NCharacterSelectButton button)
	{
		if (!button.IsSelected || !button.GetNode<Control>("%OutlineLocal").Visible)
		{
			throw new Exception("Defect portrait did not gain the actual selected state and outline");
		}
		if (!(button.GetNode<TextureRect>("%Icon").Material is ShaderMaterial shaderMaterial) || shaderMaterial.GetShaderParameter("s").AsDouble() < 0.99 || shaderMaterial.GetShaderParameter("v").AsDouble() < 1.09)
		{
			throw new Exception("Selected Defect portrait remained dimmed");
		}
	}

	private static async Task ValidateDynamicSelection(NGame game, NCharacterSelectScreen screen, string directory)
	{
		DragonSelectionBackground background = screen.GetNode<DragonSelectionBackground>("WhiteDragonSelection");
		TextureRect backgroundSceneNode = background.BackgroundSceneNode;
		Rect2 viewportRect = background.GetViewportRect();
		Vector2 logicalSize = viewportRect.Size;
		Rect2 backgroundCanvasRect = RectInViewport(background);
		Rect2 sceneCanvasRect = RectInViewport(backgroundSceneNode);
		string text = $"background: globalRect={background.GetGlobalRect()}, size={background.Size}, canvasTransform={background.GetGlobalTransformWithCanvas()}, canvasRect={backgroundCanvasRect}; scene: globalRect={backgroundSceneNode.GetGlobalRect()}, size={backgroundSceneNode.Size}, canvasTransform={backgroundSceneNode.GetGlobalTransformWithCanvas()}, canvasRect={sceneCanvasRect}; menuViewport={background.GetViewport().GetPath()}, logicalRect={viewportRect}; gameViewport={game.GetViewport().GetPath()}, gameRect={game.GetViewportRect()}";
		GD.Print("[WhiteDragonDefect] SELECTION BACKGROUND GEOMETRY: " + text);
		if (background.Size.DistanceTo(logicalSize) > 1f || backgroundSceneNode.Size.DistanceTo(logicalSize) > 1f || backgroundCanvasRect.Position.DistanceTo(viewportRect.Position) > 1f || backgroundCanvasRect.Size.DistanceTo(logicalSize) > 1f || sceneCanvasRect.Position.DistanceTo(viewportRect.Position) > 1f || sceneCanvasRect.Size.DistanceTo(logicalSize) > 1f)
		{
			throw new Exception("Character selection background did not cover its logical viewport: " + text);
		}
		if (background.MouseFilter != Control.MouseFilterEnum.Ignore || backgroundSceneNode.MouseFilter != Control.MouseFilterEnum.Ignore)
		{
			throw new Exception("Dynamic background would intercept character selection controls");
		}
		if (backgroundSceneNode.Texture != null)
		{
			Material material = backgroundSceneNode.Material;
			if (material is ShaderMaterial { Shader: not null } material2 && material2.Shader.Code.Contains("clock"))
			{
				DragonPuppet dragon = background.GetNode<DragonPuppet>("SelectionDragon");
				bool dragonWasVisible = dragon.Visible;
				bool dragonWasProcessing = dragon.IsProcessing();
				bool atmosphereWasVisible = background.ShowAtmosphere;
				string firstPath = Path.Combine(directory, "game-selection-dynamic-1.png");
				string secondPath = Path.Combine(directory, "game-selection-dynamic-2.png");
				double firstTime;
				double firstClock;
				double secondTime;
				double secondClock;
				try
				{
					dragon.Visible = false;
					dragon.SetProcess(enable: false);
					background.ShowAtmosphere = false;
					await Pause(game, 0.12);
					firstTime = background.SceneTime;
					firstClock = material2.GetShaderParameter("clock").AsDouble();
					await Capture(game, firstPath);
					await Pause(game, 1.6);
					secondTime = background.SceneTime;
					secondClock = material2.GetShaderParameter("clock").AsDouble();
					if (secondTime - firstTime < 1.5 || secondClock - firstClock < 1.5 || Math.Abs(secondClock - secondTime) > 0.1)
					{
						throw new Exception("Background shader clock did not advance independently of the frozen character");
					}
					await Capture(game, secondPath);
				}
				finally
				{
					dragon.Visible = dragonWasVisible;
					dragon.SetProcess(dragonWasProcessing);
					background.ShowAtmosphere = atmosphereWasVisible;
				}
				if (dragon.Visible != dragonWasVisible || dragon.IsProcessing() != dragonWasProcessing || background.ShowAtmosphere != atmosphereWasVisible)
				{
					throw new Exception("Background isolation did not restore the character and particle animation");
				}
				using Image first = Image.LoadFromFile(firstPath);
				using Image second = Image.LoadFromFile(secondPath);
				if (first.GetSize() != second.GetSize() || first.IsEmpty() || second.IsEmpty())
				{
					throw new Exception("Native background comparison frames were empty or mismatched");
				}
				first.Convert(Image.Format.Rgba8);
				second.Convert(Image.Format.Rgba8);
				ImageDelta[] regions = new ImageDelta[6]
				{
					AnalyzeImageDelta(first, second, "fullViewport", new Rect2(0f, 0f, 1f, 1f)),
					AnalyzeImageDelta(first, second, "clouds", new Rect2(0.08f, 0.025f, 0.49f, 0.24f)),
					AnalyzeImageDelta(first, second, "moon", new Rect2(0.64f, 0.065f, 0.155f, 0.155f)),
					AnalyzeImageDelta(first, second, "mistAndWaterfall", new Rect2(0.47f, 0.43f, 0.055f, 0.3f)),
					AnalyzeImageDelta(first, second, "waterReflection", new Rect2(0.72f, 0.785f, 0.19f, 0.19f)),
					AnalyzeImageDelta(first, second, "crystals", new Rect2(0.895f, 0.415f, 0.055f, 0.12f))
				};
				if (regions[0].NonBlackRatio < 0.8 || regions[0].ChangedRatio < 0.001 || regions[1].ChangedPixels < 20 || regions[4].ChangedPixels < 20)
				{
					throw new Exception("The isolated background did not visibly animate clouds and water, or rendered mostly black");
				}
				AssertSelectedPortrait(screen.GetNode<Control>("CharSelectButtons/ButtonContainer").GetChildren().OfType<NCharacterSelectButton>()
					.First((NCharacterSelectButton b) => b.Character is Defect));
				int videoFrames = 0;
				if (OS.GetCmdlineArgs().Contains("--white-dragon-selection-video"))
				{
					string frames = Path.Combine(directory, "selection_video_frames");
					Directory.CreateDirectory(frames);
					bool backgroundWasProcessing = background.IsProcessing();
					dragonWasProcessing = dragon.IsProcessing();
					background.SetProcess(enable: false);
					dragon.SetProcess(enable: false);
					double startTime = background.SceneTime;
					try
					{
						for (int frame = 0; frame < 144; frame++)
						{
							background.PreviewFrame(startTime + (double)frame / 24.0);
							await Capture(game, Path.Combine(frames, $"f{frame:D4}.png"));
							videoFrames++;
						}
					}
					finally
					{
						background.SetProcess(backgroundWasProcessing);
						dragon.SetProcess(dragonWasProcessing);
					}
				}
				File.WriteAllText(Path.Combine(directory, "selection-background-report.json"), JsonSerializer.Serialize(new
				{
					result = "passed",
					game = "v0.111.0",
					actualCharacterSelectButtons = true,
					selectedPortraitHighlighted = true,
					characterSwitchCleanup = true,
					fullViewportCovered = true,
					backgroundDoesNotInterceptInput = true,
					characterHiddenAndFrozenDuringComparison = true,
					drawParticlesHiddenDuringComparison = true,
					characterAndParticlesRestored = true,
					shaderClockAdvanced = true,
					sceneTime1 = firstTime,
					sceneTime2 = secondTime,
					shaderClock1 = firstClock,
					shaderClock2 = secondClock,
					screenshotWidth = first.GetWidth(),
					screenshotHeight = first.GetHeight(),
					logicalViewportWidth = logicalSize.X,
					logicalViewportHeight = logicalSize.Y,
					backgroundCanvasRect = new
					{
						x = backgroundCanvasRect.Position.X,
						y = backgroundCanvasRect.Position.Y,
						width = backgroundCanvasRect.Size.X,
						height = backgroundCanvasRect.Size.Y
					},
					sceneCanvasRect = new
					{
						x = sceneCanvasRect.Position.X,
						y = sceneCanvasRect.Position.Y,
						width = sceneCanvasRect.Size.X,
						height = sceneCanvasRect.Size.Y
					},
					pixelDifferenceThreshold = 2,
					regions = regions,
					nativeVideoFrames = videoFrames,
					nativeVideoFps = 24,
					steam = "disabled for validation"
				}, new JsonSerializerOptions
				{
					WriteIndented = true
				}));
				GD.Print($"[WhiteDragonDefect] ISOLATED DYNAMIC BACKGROUND PASSED: {regions[0].ChangedPixels} changed pixels, clouds={regions[1].ChangedPixels}, water={regions[4].ChangedPixels}, videoFrames={videoFrames}");
				return;
			}
		}
		throw new Exception("Character selection scene did not install the dynamic background shader");
	}

	private static Rect2 RectInViewport(Control control)
	{
		Transform2D globalTransformWithCanvas = control.GetGlobalTransformWithCanvas();
		Vector2[] source = new Vector2[4]
		{
			globalTransformWithCanvas * Vector2.Zero,
			globalTransformWithCanvas * new Vector2(control.Size.X, 0f),
			globalTransformWithCanvas * control.Size,
			globalTransformWithCanvas * new Vector2(0f, control.Size.Y)
		};
		Vector2 vector = new Vector2(source.Min((Vector2 p) => p.X), source.Min((Vector2 p) => p.Y));
		Vector2 vector2 = new Vector2(source.Max((Vector2 p) => p.X), source.Max((Vector2 p) => p.Y));
		return new Rect2(vector, vector2 - vector);
	}

	private static ImageDelta AnalyzeImageDelta(Image first, Image second, string name, Rect2 normalizedRegion)
	{
		int width = first.GetWidth();
		int height = first.GetHeight();
		int num = Math.Clamp((int)(normalizedRegion.Position.X * (float)width), 0, width - 1);
		int num2 = Math.Clamp((int)(normalizedRegion.Position.Y * (float)height), 0, height - 1);
		int num3 = Math.Clamp((int)(normalizedRegion.End.X * (float)width), num + 1, width);
		int num4 = Math.Clamp((int)(normalizedRegion.End.Y * (float)height), num2 + 1, height);
		byte[] data = first.GetData();
		byte[] data2 = second.GetData();
		int num5 = (num3 - num) * (num4 - num2);
		int num6 = 0;
		int num7 = 0;
		long num8 = 0L;
		for (int i = num2; i < num4; i++)
		{
			for (int j = num; j < num3; j++)
			{
				int num9 = (i * width + j) * 4;
				int num10 = Math.Abs(data[num9] - data2[num9]);
				int num11 = Math.Abs(data[num9 + 1] - data2[num9 + 1]);
				int num12 = Math.Abs(data[num9 + 2] - data2[num9 + 2]);
				if (Math.Max(num10, Math.Max(num11, num12)) >= 2)
				{
					num6++;
				}
				num8 += num10 + num11 + num12;
				if (data2[num9] + data2[num9 + 1] + data2[num9 + 2] > 12)
				{
					num7++;
				}
			}
		}
		return new ImageDelta(name, num5, num6, (double)num6 / (double)num5, (double)num8 / (double)(num5 * 3), num7, (double)num7 / (double)num5);
	}

	private static void AssertPowerActive(DragonPuppet puppet, string context)
	{
		if (puppet.CurrentPose != "power" || puppet.CurrentPowerAmount <= 0.1f || !puppet.PowerAuraVisible || puppet.CurrentWingFlapAmplitude <= 0f)
		{
			throw new Exception(context + " did not activate wing flapping and horn energy");
		}
	}

	private static async Task ValidateDeathSequence(Node game, DragonPuppet puppet, string directory, string prefix)
	{
		await WaitForDeathTime(game, puppet, 0.07f);
		if (puppet.CurrentPose != "dead_stomp")
		{
			throw new Exception(prefix + " raised-knee stomp pose missing");
		}
		if (puppet.CurrentPowerAmount > 0.001f || puppet.PowerAuraVisible)
		{
			throw new Exception(prefix + " death retained power effects");
		}
		await Capture(game, Path.Combine(directory, prefix + "-stomp-up.png"));
		await WaitForDeathTime(game, puppet, 0.34f);
		if (puppet.CurrentPose != "dead_stomp_down")
		{
			throw new Exception(prefix + " landed stomp pose missing");
		}
		await Capture(game, Path.Combine(directory, prefix + "-stomp.png"));
		await WaitForDeathTime(game, puppet, 0.78f);
		if (puppet.CurrentPose != "dead_point")
		{
			throw new Exception(prefix + " pointing pose missing");
		}
		await Capture(game, Path.Combine(directory, prefix + "-point.png"));
		float pointingX = puppet.CurrentVisualViewportX;
		await WaitForDeathTime(game, puppet, 1.25f);
		string firstRunPose = puppet.CurrentPose;
		if (!(firstRunPose == "dead_run_a") && !(firstRunPose == "dead_run_b"))
		{
			throw new Exception(prefix + " first left-running pose missing");
		}
		if (puppet.CurrentVisualViewportX >= pointingX)
		{
			throw new Exception(prefix + " did not begin moving left in viewport coordinates");
		}
		await Capture(game, Path.Combine(directory, prefix + "-run-1.png"));
		float firstRunX = puppet.CurrentVisualViewportX;
		for (int attempt = 0; attempt < 20; attempt++)
		{
			if (!(puppet.CurrentPose == firstRunPose))
			{
				break;
			}
			await Pause(game, 0.02);
		}
		string currentPose = puppet.CurrentPose;
		if ((!(currentPose == "dead_run_a") && !(currentPose == "dead_run_b")) || puppet.CurrentPose == firstRunPose)
		{
			throw new Exception(prefix + " did not alternate its running stride");
		}
		if (puppet.CurrentVisualViewportX >= firstRunX)
		{
			throw new Exception(prefix + " running stride did not keep moving left");
		}
		await Capture(game, Path.Combine(directory, prefix + "-run-2.png"));
		NGameOverScreen gameOver = null;
		if (prefix == "game-death")
		{
			await WaitForDeathTime(game, puppet, 1.85f);
			gameOver = Descendants(game).OfType<NGameOverScreen>().FirstOrDefault() ?? throw new Exception("Native defeat screen did not appear");
			if (Main.LocalDeathPuppet(gameOver) != puppet || gameOver.GetNode<NGameOverContinueButton>("%ContinueButton").IsEnabled || DeathSummaryWaitPatch.Prefix(gameOver))
			{
				throw new Exception("Defeat Continue UI did not wait for the cosmetic left escape");
			}
		}
		await WaitForDeathTime(game, puppet, 2.4299998f);
		if (puppet.CurrentTrigger != "Dead" || !puppet.DeathEscaped || puppet.CurrentVisualViewportX >= 0f)
		{
			throw new Exception(prefix + " character did not remain escaped off the left side");
		}
		await Capture(game, Path.Combine(directory, prefix + "-offscreen.png"));
		if (gameOver != null && (!gameOver.GetNode<NGameOverContinueButton>("%ContinueButton").IsEnabled || !DeathSummaryWaitPatch.Prefix(gameOver)))
		{
			throw new Exception("Defeat Continue UI did not release after the escape finished");
		}
		GD.Print($"[WhiteDragonDefect] DEATH SEQUENCE PASSED: {prefix}, viewportX={puppet.CurrentVisualViewportX:F2}, elapsed={puppet.DeathElapsed:F2}");
	}

	private static async Task WaitForDeathTime(Node game, DragonPuppet puppet, float target)
	{
		for (int attempt = 0; attempt < 250; attempt++)
		{
			if (!(puppet.DeathElapsed < target))
			{
				break;
			}
			if (!GodotObject.IsInstanceValid(puppet) || puppet.CurrentTrigger != "Dead")
			{
				throw new Exception("Death puppet was removed or reset before the sequence completed");
			}
			await Pause(game, 0.02);
		}
		if (puppet.DeathElapsed < target)
		{
			throw new Exception("Death animation stopped progressing");
		}
	}

	private static IEnumerable<Node> Descendants(Node node)
	{
		foreach (Node child in node.GetChildren())
		{
			yield return child;
			foreach (Node item in Descendants(child))
			{
				yield return item;
			}
		}
	}

	private static async Task Pause(Node node, double seconds)
	{
		await node.ToSignal(node.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
	}

	private static Image ReadTexture(Texture2D texture)
	{
		if (texture is AtlasTexture atlasTexture)
		{
			using Image image = atlasTexture.Atlas.GetImage();
			if (image.IsCompressed())
			{
				Error error = image.Decompress();
				if (error != Error.Ok)
				{
					throw new IOException("Atlas decompression failed: " + error);
				}
			}
			Rect2 region = atlasTexture.Region;
			return image.GetRegion(new Rect2I((int)region.Position.X, (int)region.Position.Y, (int)region.Size.X, (int)region.Size.Y));
		}
		Image image2 = texture.GetImage();
		if (image2.IsCompressed())
		{
			image2.Decompress();
		}
		return image2;
	}

	private static async Task ValidateLocalization(NGame game, string directory)
	{
		Mod selfMod = ModManager.Mods.FirstOrDefault((Mod m) =>
			m?.manifest != null && string.Equals(m.manifest.id, Main.ModId, StringComparison.OrdinalIgnoreCase))
			?? throw new Exception("WhiteDragonDefect mod entry not found in ModManager.Mods");

		string originalLang = LocManager.Instance.Language;
		var results = new List<object>();
		string[] visualCheckLangs = new string[4] { "kor", "eng", "jpn", "zhs" };

		try
		{
			foreach (string lang in ModLocalization.SupportedLanguages)
			{
				LocManager.Instance.SetLanguage(lang);
				await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);

				LocalizedModInfo expected = ModLocalization.GetInfo(lang);
				if (selfMod.manifest.name != expected.Name)
				{
					throw new Exception($"Manifest name mismatch for '{lang}': actual='{selfMod.manifest.name}' expected='{expected.Name}'");
				}
				if (selfMod.manifest.description != expected.Description)
				{
					throw new Exception($"Manifest description mismatch for '{lang}'");
				}

				string? uiTitle = null;
				string? uiDesc = null;
				if (visualCheckLangs.Contains(lang))
				{
					CanvasLayer locLayer = new CanvasLayer { Layer = 128 };
					game.AddChild(locLayer, forceReadableName: false, Node.InternalMode.Disabled);
					NModdingScreen screen = NModdingScreen.Create();
					locLayer.AddChild(screen, forceReadableName: false, Node.InternalMode.Disabled);
					screen.OnSubmenuOpened();
					await Pause(game, 0.2);

					NModMenuRow? row = Descendants(screen).OfType<NModMenuRow>()
						.FirstOrDefault((NModMenuRow r) => r.Mod?.manifest?.id == Main.ModId);
					if (row == null)
					{
						throw new Exception($"NModMenuRow for WhiteDragonDefect missing in language '{lang}'");
					}

					screen.OnRowSelected(row);
					await Pause(game, 0.25);

					NModInfoContainer? info = Descendants(screen).OfType<NModInfoContainer>().FirstOrDefault();
					RichTextLabel? titleLabel = info?.GetNodeOrNull<RichTextLabel>("ModTitle");
					RichTextLabel? descLabel = info?.GetNodeOrNull<RichTextLabel>("ModDescription");
					uiTitle = titleLabel?.Text;
					uiDesc = descLabel?.Text;

					if (string.IsNullOrEmpty(uiTitle) || !uiTitle.Contains(expected.Name, StringComparison.Ordinal))
					{
						throw new Exception($"ModTitle UI mismatch for '{lang}': actual='{uiTitle}' expected='{expected.Name}'");
					}
					if (string.IsNullOrEmpty(uiDesc) || !uiDesc.Contains(expected.Description, StringComparison.Ordinal))
					{
						throw new Exception($"ModDescription UI mismatch for '{lang}': actual='{uiDesc}'");
					}

					await Capture(game, Path.Combine(directory, $"loc_modscreen_{lang}.png"));
					locLayer.QueueFree();
					await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
				}

				results.Add(new
				{
					language = lang,
					manifestName = selfMod.manifest.name,
					uiVerified = visualCheckLangs.Contains(lang),
					uiTitle
				});
			}

			File.WriteAllText(Path.Combine(directory, "localization_report.json"), JsonSerializer.Serialize(new
			{
				result = "passed",
				totalLanguages = results.Count,
				languages = results
			}, new JsonSerializerOptions { WriteIndented = true }));

			GD.Print($"[WhiteDragonDefect] LOCALIZATION PASSED ({results.Count} languages verified, 4 UI captures).");
		}
		finally
		{
			LocManager.Instance.SetLanguage(originalLang);
			await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
		}
	}

	private static async Task Capture(Node node, string path)
	{
		await node.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
		using Image image = node.GetViewport().GetTexture().GetImage();
		Error error = (path.EndsWith(".jpg") ? image.SaveJpg(path, 0.9f) : image.SavePng(path));
		if (error != Error.Ok)
		{
			throw new IOException("Screenshot: " + error);
		}
	}
}
