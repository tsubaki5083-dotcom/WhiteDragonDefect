using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Godot;
using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.GameOverScreen;

namespace WhiteDragonDefect;

[ModInitializer("Initialize")]
public static class Main
{
	public const string ModId = "WhiteDragonDefect";

	// Static target declaration for STS2-SkinChanger's DirectCharacterRuntimeTargetScanner.
	public const string TargetCharacterId = "defect";

	private static string? _directoryPath;

	private static readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

	public static readonly HashSet<string> CardNames = new HashSet<string>(CardPortraitCatalog.Paths.Keys, StringComparer.Ordinal);

	public static readonly string[] DeathPoseNames = new string[5] { "dead_stomp", "dead_stomp_down", "dead_point", "dead_run_a", "dead_run_b" };

	private static bool? _isSkinChangerLoaded;

	private static bool? _isSkinManagerLoaded;

	private static DateTime _skinManagerChoicesMtimeUtc;

	private static bool _skinManagerBodyEnabled = true;

	public static string DirectoryPath => _directoryPath ??= ResolveDirectoryPath();

	public static bool IsSkinChangerLoaded => _isSkinChangerLoaded ??=
		HasLoadedAssembly("Gurio.SkinChanger") ||
		HasLoadedAssembly("STS2SkinChanger") ||
		HasLoadedType("STS2SkinChanger.Entry");

	public static bool IsSkinManagerLoaded => _isSkinManagerLoaded ??=
		HasLoadedAssembly("Sts2SkinManager") ||
		HasLoadedType("Sts2SkinManager.MainFile");

	private static bool HasLoadedAssembly(string assemblyName)
	{
		try
		{
			foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				if (string.Equals(assembly.GetName().Name, assemblyName, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool HasLoadedType(string fullTypeName)
	{
		try
		{
			foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				if (assembly.GetType(fullTypeName, throwOnError: false) != null)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static string ResolveDirectoryPath()
	{
		try
		{
			string? location = typeof(Main).Assembly.Location;
			if (!string.IsNullOrWhiteSpace(location))
			{
				string? dir = Path.GetDirectoryName(location);
				if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(Path.Combine(dir, "assets")))
				{
					return dir;
				}
			}
		}
		catch
		{
		}

		// Fallback when loaded from an in-memory stream (e.g. STS2-SkinChanger cross-version adapter).
		try
		{
			foreach (Mod mod in ModManager.Mods)
			{
				if (mod?.manifest != null &&
				    string.Equals(mod.manifest.id, ModId, StringComparison.OrdinalIgnoreCase) &&
				    !string.IsNullOrWhiteSpace(mod.path) &&
				    Directory.Exists(Path.Combine(mod.path, "assets")))
				{
					return mod.path;
				}
			}
		}
		catch
		{
		}

		string? fallbackLocation = Path.GetDirectoryName(typeof(Main).Assembly.Location);
		return string.IsNullOrWhiteSpace(fallbackLocation) ? AppContext.BaseDirectory : fallbackLocation;
	}

	/// <summary>
	/// Returns whether the character puppet / background / rest / shop body visuals should be applied.
	/// Under STS2-SkinChanger, activation/deactivation of this assembly already scopes the body.
	/// Under Sts2SkinManager, respects the "Vanilla body / Selected look" mixed-mod toggle and
	/// alternate Defect skin choices so card art can still be used independently.
	/// </summary>
	public static bool IsBodyEnabled()
	{
		if (IsSkinChangerLoaded || !IsSkinManagerLoaded)
		{
			return true;
		}

		try
		{
			string choicesPath = Path.Combine(OS.GetUserDataDir(), "Sts2SkinManager", "skin_choices.json");
			if (!File.Exists(choicesPath))
			{
				return true;
			}

			DateTime mtime = File.GetLastWriteTimeUtc(choicesPath);
			if (mtime == _skinManagerChoicesMtimeUtc)
			{
				return _skinManagerBodyEnabled;
			}

			bool enabled = true;
			using (JsonDocument doc = JsonDocument.Parse(File.ReadAllText(choicesPath)))
			{
				JsonElement root = doc.RootElement;
				if (root.TryGetProperty("_vanilla_body_mods", out JsonElement vanillaBody) &&
				    vanillaBody.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement item in vanillaBody.EnumerateArray())
					{
						if (item.ValueKind == JsonValueKind.String &&
						    string.Equals(item.GetString(), ModId, StringComparison.OrdinalIgnoreCase))
						{
							enabled = false;
							break;
						}
					}
				}

				if (enabled &&
				    root.TryGetProperty("defect", out JsonElement defectNode) &&
				    defectNode.ValueKind == JsonValueKind.Object)
				{
					bool userChosen = defectNode.TryGetProperty("user_chosen", out JsonElement chosenEl) &&
					                  chosenEl.ValueKind == JsonValueKind.True;
					string? active = defectNode.TryGetProperty("active", out JsonElement activeEl) &&
					                 activeEl.ValueKind == JsonValueKind.String
						? activeEl.GetString()
						: null;
					if (userChosen && !string.Equals(active, ModId, StringComparison.OrdinalIgnoreCase))
					{
						enabled = false;
					}
				}
			}

			_skinManagerChoicesMtimeUtc = mtime;
			_skinManagerBodyEnabled = enabled;
			return enabled;
		}
		catch
		{
			return true;
		}
	}

	public static void Initialize()
	{
		try
		{
			ScriptManagerBridge.LookupScriptsInAssembly(typeof(Main).Assembly);
		}
		catch (ArgumentException)
		{
			// Already registered (e.g. by STS2-SkinChanger's EnsureProviderGodotScripts).
		}

		string cardsDir = Path.Combine(DirectoryPath, "assets", "cards");
		if (Directory.Exists(cardsDir))
		{
			foreach (string item in Directory.EnumerateFiles(cardsDir, "*.png"))
			{
				CardNames.Add(Path.GetFileNameWithoutExtension(item));
			}
		}

		new Harmony(ModId).PatchAll(typeof(Main).Assembly);
		ModLocalization.Initialize();
		GD.Print($"[WhiteDragonDefect] Loaded skin and {CardNames.Count} card illustrations; visual-only (SkinManager & SkinChanger compatible, {ModLocalization.SupportedLanguages.Length} languages).");
	}

	public static Texture2D Texture(string relative)
	{
		if (Textures.TryGetValue(relative, out Texture2D? value) && GodotObject.IsInstanceValid(value))
		{
			return value;
		}

		string diskPath = Path.Combine(DirectoryPath, relative);
		if (File.Exists(diskPath))
		{
			using Image image = Image.LoadFromFile(diskPath);
			if (image == null || image.IsEmpty())
			{
				throw new IOException("Cannot read skin texture " + relative);
			}
			if (relative.StartsWith("assets/cards/", StringComparison.OrdinalIgnoreCase) && image.GetWidth() > 768)
			{
				image.Resize(768, Math.Max(1, (int)(768f * (float)image.GetHeight() / (float)image.GetWidth())), Image.Interpolation.Lanczos);
			}
			value = ImageTexture.CreateFromImage(image);
			Textures[relative] = value;
			return value;
		}

		if (relative.StartsWith("assets/cards/", StringComparison.OrdinalIgnoreCase))
		{
			string stem = Path.GetFileNameWithoutExtension(relative);
			if (CardPortraitCatalog.Paths.TryGetValue(stem, out string? resPath) && ResourceLoader.Exists(resPath))
			{
				Texture2D? loaded = ResourceLoader.Load<Texture2D>(resPath, null, ResourceLoader.CacheMode.Reuse);
				if (loaded != null)
				{
					Textures[relative] = loaded;
					return loaded;
				}
			}
		}

		throw new IOException("Cannot read skin texture " + relative);
	}

	public static Texture2D Face()
	{
		if (Textures.TryGetValue("@face", out Texture2D? value) && GodotObject.IsInstanceValid(value))
		{
			return value;
		}
		using Image image = Image.LoadFromFile(Path.Combine(DirectoryPath, "assets/dragon_idle.png"));
		using Image image2 = image.GetRegion(new Rect2I(408, 20, 320, 320));
		image2.Resize(128, 128, Image.Interpolation.Lanczos);
		value = ImageTexture.CreateFromImage(image2);
		Textures["@face"] = value;
		return value;
	}

	public static DragonPuppet Attach(NCreatureVisuals visuals)
	{
		DragonPuppet? nodeOrNull = visuals.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet");
		if (nodeOrNull != null)
		{
			return nodeOrNull;
		}
		DragonPuppet dragonPuppet = new DragonPuppet
		{
			Name = "WhiteDragonPuppet",
			Height = 310f,
			HiddenBody = visuals.Body,
			CombatCreature = (visuals.GetParent() as NCreature)?.Entity
		};
		visuals.AddChild(dragonPuppet, forceReadableName: false, Node.InternalMode.Disabled);
		visuals.Body.Visible = false;
		visuals.Bounds.OffsetTop = -308f;
		visuals.Bounds.OffsetLeft = -117f;
		visuals.Bounds.OffsetRight = 117f;
		return dragonPuppet;
	}

	public static float ScenePoseHeight(Node2D body, string pose, float setupHeight)
	{
		float num = new MegaSprite(body).GetSkeleton()?.GetBounds().Size.Y ?? 0f;
		if (num <= 0f)
		{
			num = setupHeight;
		}
		float num2 = num * Math.Abs(body.Scale.Y);
		using Image image = Texture("assets/poses/" + pose + ".png").GetImage();
		Rect2I usedRect = image.GetUsedRect();
		if (usedRect.Size.Y <= 0)
		{
			throw new IOException("Empty scene pose: " + pose);
		}
		return num2 * (float)image.GetHeight() / (float)usedRect.Size.Y;
	}

	public static void ReplaceBackground(NCharacterSelectScreen screen, CharacterModel? character)
	{
		DragonSelectionBackground? nodeOrNull = screen.GetNodeOrNull<DragonSelectionBackground>("WhiteDragonSelection");
		if (character is not Defect || !IsBodyEnabled())
		{
			if (nodeOrNull != null)
			{
				screen.RemoveChild(nodeOrNull);
				nodeOrNull.QueueFree();
			}
			return;
		}
		Control? animatedBg = screen.GetNodeOrNull<Control>("AnimatedBg");
		if (animatedBg != null)
		{
			foreach (Node child in animatedBg.GetChildren())
			{
				if (child is CanvasItem canvasItem)
				{
					canvasItem.Visible = false;
				}
			}
		}
		if (nodeOrNull == null)
		{
			DragonSelectionBackground dragonSelectionBackground = new DragonSelectionBackground
			{
				Name = "WhiteDragonSelection",
				MouseFilter = Control.MouseFilterEnum.Ignore
			};
			screen.AddChild(dragonSelectionBackground, forceReadableName: false, Node.InternalMode.Disabled);
			screen.MoveChild(dragonSelectionBackground, 0);
			dragonSelectionBackground.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect, Control.LayoutPresetMode.Minsize);
			GD.Print("[WhiteDragonDefect] Character-select animation replaced.");
		}
	}

	public static DragonPuppet? LocalDeathPuppet(NGameOverScreen screen)
	{
		return (from v in screen.GetNodeOrNull<Control>("%CreatureContainer")?.GetChildren().OfType<NCreatureVisuals>()
			select v.GetNodeOrNull<DragonPuppet>("WhiteDragonPuppet")).FirstOrDefault((DragonPuppet? p) => p?.CurrentTrigger == "Dead" && p.CombatCreature != null && LocalContext.IsMe(p.CombatCreature));
	}
}
