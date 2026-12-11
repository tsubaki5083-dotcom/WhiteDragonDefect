using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace WhiteDragonDefect;

[ScriptPath("res://WhiteDragonDefect/src/DragonPuppet.cs")]
public class DragonPuppet : Node2D
{
	public new class MethodName : Node2D.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName Trigger = "Trigger";

		public static readonly StringName ClearCardVisuals = "ClearCardVisuals";

		public static readonly StringName PreviewFrame = "PreviewFrame";

		public static readonly StringName PreviewDeathFrame = "PreviewDeathFrame";

		public static readonly StringName PreviewHitFrame = "PreviewHitFrame";

		public static readonly StringName PreviewIdleFrame = "PreviewIdleFrame";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName DeathExitOffsetX = "DeathExitOffsetX";
	}

	public new class PropertyName : Node2D.PropertyName
	{
		public static readonly StringName Height = "Height";

		public static readonly StringName BasePose = "BasePose";

		public static readonly StringName AnchorUv = "AnchorUv";

		public static readonly StringName IdleMotionScale = "IdleMotionScale";

		public static readonly StringName BaseTexturePath = "BaseTexturePath";

		public static readonly StringName DeathElapsed = "DeathElapsed";

		public static readonly StringName DeathEscaped = "DeathEscaped";

		public static readonly StringName IsPlayingHit = "IsPlayingHit";

		public static readonly StringName CurrentVisualOffset = "CurrentVisualOffset";

		public static readonly StringName CurrentVisualViewportX = "CurrentVisualViewportX";

		public static readonly StringName CurrentPowerAmount = "CurrentPowerAmount";

		public static readonly StringName CurrentWingFlapAmplitude = "CurrentWingFlapAmplitude";

		public static readonly StringName PowerAuraVisible = "PowerAuraVisible";

		public static readonly StringName CurrentBasePose = "CurrentBasePose";

		public static readonly StringName CurrentBaseTexturePath = "CurrentBaseTexturePath";

		public static readonly StringName IsTired = "IsTired";

		public static readonly StringName HiddenBody = "HiddenBody";

		public static readonly StringName CurrentTrigger = "CurrentTrigger";

		public static readonly StringName CurrentCard = "CurrentCard";

		public static readonly StringName CurrentPose = "CurrentPose";

		public static readonly StringName _material = "_material";

		public static readonly StringName _time = "_time";

		public static readonly StringName _triggerTime = "_triggerTime";

		public static readonly StringName _trigger = "_trigger";

		public static readonly StringName _mesh = "_mesh";

		public static readonly StringName _spell = "_spell";

		public static readonly StringName _hornAura = "_hornAura";

		public static readonly StringName _cardTime = "_cardTime";

		public static readonly StringName _poseName = "_poseName";

		public static readonly StringName _loadedPoseTexture = "_loadedPoseTexture";

		public static readonly StringName _activeBasePose = "_activeBasePose";
	}

	public new class SignalName : Node2D.SignalName
	{
	}

	public const float DeathSequenceDuration = 2.35f;

	public const float HitAnimationDuration = 0.65f;

	private ShaderMaterial _material;

	private double _time;

	private double _triggerTime = -10.0;

	private string _trigger = "Idle";

	private MeshInstance2D _mesh;

	private readonly List<MeshInstance2D> _ghosts = new List<MeshInstance2D>();

	private CardSpellEffect _spell;

	private HornPowerAura _hornAura;

	private CardMotion? _card;

	private double _cardTime = -10.0;

	private string _poseName = "idle";

	private string _loadedPoseTexture = "idle";

	private string _activeBasePose = "idle";

	private const string ShaderCode = "shader_type canvas_item;\nuniform float clock = 0.0;\nuniform float height = 310.0;\nuniform float motion = 1.0;\nuniform float flash = 0.0;\nuniform float arm_pose = 0.0;\nuniform float wing_pose = 0.0;\nuniform vec2 base_anchor = vec2(0.54, 0.985);\nuniform float seated = 0.0;\nuniform float fatigue = 0.0;\nuniform float power_amount = 0.0;\nuniform sampler2D pose_texture : source_color, filter_linear;\nuniform float pose_mix = 0.0;\nvarying vec4 canvas_tint;\nuniform vec4 flash_color : source_color = vec4(0.8, 0.65, 1.0, 1.0);\nvoid vertex() {\n    canvas_tint = COLOR;\n    float t = clock;\n    float size = height / 310.0;\n    // A seated character breathes above the hips. Its contact with the\n    // bench stays fixed while the hair, wings and hanging skirt move.\n    float seat_motion = mix(1.0, smoothstep(0.0, 0.08, abs(UV.y - base_anchor.y)), seated);\n    float breath_mask = mix(1.0 - UV.y, 1.0 - smoothstep(base_anchor.y - 0.16, base_anchor.y, UV.y), seated);\n    float floor_lock = 1.0 - smoothstep(0.84, 1.0, UV.y);\n    float left_wing = (1.0 - smoothstep(0.30, 0.46, UV.x)) * smoothstep(0.12, 0.24, UV.y) * (1.0 - smoothstep(0.38, 0.50, UV.y));\n    float right_wing = smoothstep(0.70, 0.90, UV.x) * smoothstep(0.17, 0.27, UV.y) * (1.0 - smoothstep(0.40, 0.50, UV.y));\n    float hair = (1.0 - smoothstep(0.36, 0.53, UV.x)) * smoothstep(0.28, 0.44, UV.y) * (1.0 - smoothstep(0.71, 0.86, UV.y));\n    float skirt = smoothstep(0.50, 0.78, UV.y) * floor_lock;\n    VERTEX.y -= sin(t * mix(1.65, 1.02, fatigue)) * breath_mask * mix(1.3, 2.4, fatigue) * size * motion;\n    VERTEX.x += (sin(t * 1.1 + UV.y * 4.0) * hair * 1.8 + sin(t * 1.0 + UV.y * 7.0) * skirt * 1.1) * size * motion * seat_motion;\n    VERTEX.y += sin(t * 1.45 + UV.x * 2.0) * (left_wing + right_wing) * 2.4 * size * motion * seat_motion;\n    // The raised power wings extend above the normal wing masks. Fade\n    // each beat toward its root, keeping the horn/face/torso still.\n    float power_left_wing = (1.0 - smoothstep(0.40, 0.52, UV.x)) * (1.0 - smoothstep(0.31, 0.42, UV.y));\n    float power_right_wing = smoothstep(0.67, 0.76, UV.x) * (1.0 - smoothstep(0.35, 0.45, UV.y));\n    VERTEX.y += sin(t * 12.0) * (power_left_wing + power_right_wing) * power_amount * 30.0 * size;\n    float arm = smoothstep(0.63, 0.81, UV.x) * smoothstep(0.20, 0.26, UV.y) * (1.0 - smoothstep(0.36, 0.50, UV.y));\n    VERTEX.y -= arm * arm_pose * 18.0 * size;\n    VERTEX.x += arm * arm_pose * 6.0 * size;\n    VERTEX.y -= (left_wing + right_wing) * wing_pose * 7.0 * size;\n    float tail = (1.0 - smoothstep(0.20, 0.32, UV.x)) * smoothstep(0.45, 0.62, UV.y) * (1.0 - smoothstep(0.80, 0.9, UV.y));\n    VERTEX.x += tail * sin(t * 1.2) * 2.0 * size * motion * seat_motion;\n}\nvoid fragment() {\n    COLOR = mix(texture(TEXTURE, UV), texture(pose_texture, UV), pose_mix) * canvas_tint;\n    COLOR.rgb = mix(COLOR.rgb, flash_color.rgb, flash);\n}";

	public float Height { get; set; } = 310f;

	public string BasePose { get; set; } = "idle";

	public Vector2 AnchorUv { get; set; } = new Vector2(0.54f, 0.985f);

	public float IdleMotionScale { get; set; } = 1f;

	public string BaseTexturePath
	{
		get
		{
			if (!(BasePose == "idle"))
			{
				return "assets/poses/" + BasePose + ".png";
			}
			return "assets/dragon_idle.png";
		}
	}

	public Creature? CombatCreature { get; set; }

	public float DeathElapsed
	{
		get
		{
			if (!(_trigger == "Dead"))
			{
				return 0f;
			}
			return (float)(_time - _triggerTime);
		}
	}

	public bool DeathEscaped
	{
		get
		{
			if (_trigger == "Dead")
			{
				return DeathElapsed >= 2.35f;
			}
			return false;
		}
	}

	public bool IsPlayingHit
	{
		get
		{
			if (_trigger == "Hit")
			{
				return _time - _triggerTime < 0.6499999761581421;
			}
			return false;
		}
	}

	public Vector2 CurrentVisualOffset
	{
		get
		{
			if (_mesh != null)
			{
				return _mesh.Position;
			}
			return Vector2.Zero;
		}
	}

	public float CurrentVisualViewportX
	{
		get
		{
			if (_mesh != null)
			{
				return _mesh.GetGlobalTransformWithCanvas().Origin.X;
			}
			return GetGlobalTransformWithCanvas().Origin.X;
		}
	}

	public float CurrentPowerAmount { get; private set; }

	public float CurrentWingFlapAmplitude => CurrentPowerAmount * 30f;

	public bool PowerAuraVisible
	{
		get
		{
			if (_hornAura != null)
			{
				return _hornAura.Visible;
			}
			return false;
		}
	}

	public string CurrentBasePose => _activeBasePose;

	public string CurrentBaseTexturePath
	{
		get
		{
			if (!(_activeBasePose == "idle"))
			{
				return "assets/poses/" + _activeBasePose + ".png";
			}
			return "assets/dragon_idle.png";
		}
	}

	public bool IsTired
	{
		get
		{
			Creature combatCreature = CombatCreature;
			if (BasePose == "idle" && combatCreature != null && combatCreature.IsAlive && combatCreature.MaxHp > 0)
			{
				return combatCreature.GetHpPercentRemaining() <= 0.3;
			}
			return false;
		}
	}

	public Node2D? HiddenBody { get; set; }

	public string CurrentTrigger => _trigger;

	public string? CurrentCard => _card?.Card;

	public string CurrentPose => _poseName;

	public override void _Ready()
	{
		Texture2D texture2D = Main.Texture(BaseTexturePath);
		_poseName = BasePose;
		_loadedPoseTexture = BasePose;
		_activeBasePose = BasePose;
		float num = Height * (float)texture2D.GetWidth() / (float)texture2D.GetHeight();
		Vector3[] array = new Vector3[1617];
		Vector2[] array2 = new Vector2[array.Length];
		List<int> list = new List<int>();
		for (int i = 0; i <= 48; i++)
		{
			for (int j = 0; j <= 32; j++)
			{
				Vector2 vector = new Vector2((float)j / 32f, (float)i / 48f);
				int num2 = i * 33 + j;
				array2[num2] = vector;
				array[num2] = new Vector3((vector.X - AnchorUv.X) * num, (vector.Y - AnchorUv.Y) * Height, 0f);
				if (j != 32 && i != 48)
				{
					int num3 = num2 + 32 + 1;
					list.AddRange(new int[6]
					{
						num2,
						num2 + 1,
						num3,
						num2 + 1,
						num3 + 1,
						num3
					});
				}
			}
		}
		Godot.Collections.Array array3 = new Godot.Collections.Array();
		array3.Resize(13);
		array3[0] = array;
		array3[4] = array2;
		array3[12] = list.ToArray();
		ArrayMesh arrayMesh = new ArrayMesh();
		arrayMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, array3, null, null, (Mesh.ArrayFormat)0L);
		_material = new ShaderMaterial
		{
			Shader = new Shader
			{
				Code = "shader_type canvas_item;\nuniform float clock = 0.0;\nuniform float height = 310.0;\nuniform float motion = 1.0;\nuniform float flash = 0.0;\nuniform float arm_pose = 0.0;\nuniform float wing_pose = 0.0;\nuniform vec2 base_anchor = vec2(0.54, 0.985);\nuniform float seated = 0.0;\nuniform float fatigue = 0.0;\nuniform float power_amount = 0.0;\nuniform sampler2D pose_texture : source_color, filter_linear;\nuniform float pose_mix = 0.0;\nvarying vec4 canvas_tint;\nuniform vec4 flash_color : source_color = vec4(0.8, 0.65, 1.0, 1.0);\nvoid vertex() {\n    canvas_tint = COLOR;\n    float t = clock;\n    float size = height / 310.0;\n    // A seated character breathes above the hips. Its contact with the\n    // bench stays fixed while the hair, wings and hanging skirt move.\n    float seat_motion = mix(1.0, smoothstep(0.0, 0.08, abs(UV.y - base_anchor.y)), seated);\n    float breath_mask = mix(1.0 - UV.y, 1.0 - smoothstep(base_anchor.y - 0.16, base_anchor.y, UV.y), seated);\n    float floor_lock = 1.0 - smoothstep(0.84, 1.0, UV.y);\n    float left_wing = (1.0 - smoothstep(0.30, 0.46, UV.x)) * smoothstep(0.12, 0.24, UV.y) * (1.0 - smoothstep(0.38, 0.50, UV.y));\n    float right_wing = smoothstep(0.70, 0.90, UV.x) * smoothstep(0.17, 0.27, UV.y) * (1.0 - smoothstep(0.40, 0.50, UV.y));\n    float hair = (1.0 - smoothstep(0.36, 0.53, UV.x)) * smoothstep(0.28, 0.44, UV.y) * (1.0 - smoothstep(0.71, 0.86, UV.y));\n    float skirt = smoothstep(0.50, 0.78, UV.y) * floor_lock;\n    VERTEX.y -= sin(t * mix(1.65, 1.02, fatigue)) * breath_mask * mix(1.3, 2.4, fatigue) * size * motion;\n    VERTEX.x += (sin(t * 1.1 + UV.y * 4.0) * hair * 1.8 + sin(t * 1.0 + UV.y * 7.0) * skirt * 1.1) * size * motion * seat_motion;\n    VERTEX.y += sin(t * 1.45 + UV.x * 2.0) * (left_wing + right_wing) * 2.4 * size * motion * seat_motion;\n    // The raised power wings extend above the normal wing masks. Fade\n    // each beat toward its root, keeping the horn/face/torso still.\n    float power_left_wing = (1.0 - smoothstep(0.40, 0.52, UV.x)) * (1.0 - smoothstep(0.31, 0.42, UV.y));\n    float power_right_wing = smoothstep(0.67, 0.76, UV.x) * (1.0 - smoothstep(0.35, 0.45, UV.y));\n    VERTEX.y += sin(t * 12.0) * (power_left_wing + power_right_wing) * power_amount * 30.0 * size;\n    float arm = smoothstep(0.63, 0.81, UV.x) * smoothstep(0.20, 0.26, UV.y) * (1.0 - smoothstep(0.36, 0.50, UV.y));\n    VERTEX.y -= arm * arm_pose * 18.0 * size;\n    VERTEX.x += arm * arm_pose * 6.0 * size;\n    VERTEX.y -= (left_wing + right_wing) * wing_pose * 7.0 * size;\n    float tail = (1.0 - smoothstep(0.20, 0.32, UV.x)) * smoothstep(0.45, 0.62, UV.y) * (1.0 - smoothstep(0.80, 0.9, UV.y));\n    VERTEX.x += tail * sin(t * 1.2) * 2.0 * size * motion * seat_motion;\n}\nvoid fragment() {\n    COLOR = mix(texture(TEXTURE, UV), texture(pose_texture, UV), pose_mix) * canvas_tint;\n    COLOR.rgb = mix(COLOR.rgb, flash_color.rgb, flash);\n}"
			}
		};
		_material.SetShaderParameter("height", Height);
		_material.SetShaderParameter("pose_texture", texture2D);
		_material.SetShaderParameter("base_anchor", AnchorUv);
		_material.SetShaderParameter("seated", (BasePose == "rest") ? 1f : 0f);
		_mesh = new MeshInstance2D
		{
			Name = "DragonMesh",
			Mesh = arrayMesh,
			Texture = texture2D,
			Material = _material
		};
		AddChild(_mesh, forceReadableName: false, InternalMode.Disabled);
		_hornAura = new HornPowerAura
		{
			Height = Height,
			AnchorUv = AnchorUv,
			TextureAspect = (float)texture2D.GetWidth() / (float)texture2D.GetHeight(),
			ZIndex = 2,
			Visible = false
		};
		_mesh.AddChild(_hornAura, forceReadableName: false, InternalMode.Disabled);
		for (int k = 0; k < 2; k++)
		{
			MeshInstance2D meshInstance2D = new MeshInstance2D
			{
				Mesh = arrayMesh,
				Texture = texture2D,
				Material = _material,
				ZIndex = -1,
				Visible = false
			};
			AddChild(meshInstance2D, forceReadableName: false, InternalMode.Disabled);
			_ghosts.Add(meshInstance2D);
		}
		_spell = new CardSpellEffect
		{
			Scale = Vector2.One * (Height / 310f),
			ZIndex = 1
		};
		AddChild(_spell, forceReadableName: false, InternalMode.Disabled);
	}

	public void PlayCard(string card, int? pulseCount = null)
	{
		if (!(_trigger == "Dead") && !IsPlayingHit)
		{
			_card = CardMotion.For(card);
			if (pulseCount.HasValue)
			{
				_card = _card with
				{
					Pulses = Math.Clamp(pulseCount.Value, 0, 12)
				};
			}
			_cardTime = _time;
			_spell.Motion = _card;
		}
	}

	public void Trigger(string name)
	{
		if ((!(_trigger == "Dead") || (!(name == "Dead") && CombatCreature != null && !CombatCreature.IsDead)) && (!IsPlayingHit || name == "Hit" || name == "Dead"))
		{
			_trigger = name;
			_triggerTime = _time;
			if ((name == "Dead" || name == "Hit") ? true : false)
			{
				ClearCardVisuals();
			}
		}
	}

	private void ClearCardVisuals()
	{
		_card = null;
		_spell.Progress = 1f;
		_spell.QueueRedraw();
		foreach (MeshInstance2D ghost in _ghosts)
		{
			ghost.Visible = false;
		}
		CurrentPowerAmount = 0f;
		_hornAura.Strength = 0f;
		_hornAura.Visible = false;
	}

	public void PreviewFrame(string card, float phase, double time)
	{
		_time = time;
		_trigger = "Idle";
		_card = CardMotion.For(card);
		_cardTime = _time - (double)(phase * _card.Duration);
		_spell.Motion = _card;
		_Process(0.0);
	}

	public void PreviewDeathFrame(float elapsed, double time)
	{
		_time = time;
		_trigger = "Dead";
		_triggerTime = time - (double)elapsed;
		_card = null;
		_Process(0.0);
	}

	public void PreviewHitFrame(float elapsed, double time)
	{
		_time = time;
		_trigger = "Hit";
		_triggerTime = time - (double)Math.Max(0f, elapsed);
		ClearCardVisuals();
		_Process(0.0);
	}

	public void PreviewIdleFrame(double time)
	{
		_time = time;
		_trigger = "Idle";
		_triggerTime = time;
		ClearCardVisuals();
		_Process(0.0);
	}

	public override void _Process(double delta)
	{
		_time += delta;
		if (GodotObject.IsInstanceValid(HiddenBody))
		{
			HiddenBody.Visible = false;
		}
		string text = (IsTired ? "tired" : BasePose);
		if (_activeBasePose != text)
		{
			string activeBasePose = _activeBasePose;
			_activeBasePose = text;
			Texture2D texture2D = Main.Texture(CurrentBaseTexturePath);
			_mesh.Texture = texture2D;
			foreach (MeshInstance2D ghost in _ghosts)
			{
				ghost.Texture = texture2D;
			}
			if (_loadedPoseTexture == activeBasePose)
			{
				_material.SetShaderParameter("pose_texture", texture2D);
				_loadedPoseTexture = text;
			}
		}
		float num = (float)(_time - _triggerTime);
		Vector2 zero = Vector2.Zero;
		Vector2 one = Vector2.One;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		float weight = 0f;
		float num6 = 0f;
		string text2 = _activeBasePose;
		Color color = new Color(0.8f, 0.65f, 1f);
		_mesh.Modulate = Colors.White;
		_mesh.Visible = !DeathEscaped;
		bool flag;
		switch (_trigger)
		{
		case "Attack":
		case "Cast":
		case "PowerUp":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			float num7 = ((_trigger == "PowerUp") ? 0.8f : 0.55f);
			float num8 = Mathf.Sin(Mathf.Clamp(num / num7, 0f, 1f) * (float)Math.PI);
			zero.X = num8 * (float)((_trigger == "Attack") ? 27 : 7);
			num2 = num8 * ((_trigger == "Attack") ? 0.035f : (-0.015f));
			num3 = num8 * 0.18f;
			text2 = ((_trigger == "Attack") ? "attack" : ((_trigger == "PowerUp") ? "power" : "cast"));
			float num9 = Mathf.Clamp(num / num7, 0f, 1f);
			if (_trigger == "PowerUp")
			{
				weight = num9;
			}
			num6 = Mathf.SmoothStep(0.04f, 0.19f, num9) * (1f - Mathf.SmoothStep(0.72f, 0.96f, num9));
			if (num > num7)
			{
				_trigger = "Idle";
			}
		}
		else if (_trigger == "Hit")
		{
			float num10 = Mathf.Clamp(num / 0.65f, 0f, 1f);
			float num11 = Mathf.SmoothStep(0f, 0.12f, num10) * (1f - Mathf.SmoothStep(0.3f, 1f, num10));
			float num12 = Height / 310f;
			float num13 = Mathf.Sin(num * 64f) * Mathf.Exp((0f - num) * 15f) * 1.6f;
			text2 = "hit";
			num6 = Mathf.SmoothStep(0f, 0.14f, num10) * (1f - Mathf.SmoothStep(0.72f, 1f, num10));
			zero.X = (-11f * num11 + num13) * num12;
			zero.Y = -0.8f * num11 * num12;
			num2 = -0.045f * num11 + num13 * 0.0018f;
			num3 = Mathf.Sin(Mathf.Clamp(num10 / 0.24f, 0f, 1f) * (float)Math.PI) * 0.28f;
			color = new Color(1f, 0.4f, 0.48f);
			if (num >= 0.65f)
			{
				_trigger = "Idle";
			}
		}
		else if (_trigger == "Dead")
		{
			num6 = 1f;
			if (num < 0.5f)
			{
				text2 = ((num < 0.22f) ? "dead_stomp" : "dead_stomp_down");
				float num14 = Mathf.Sin(Mathf.Clamp((num - 0.22f) / 0.28f, 0f, 1f) * (float)Math.PI);
				zero.Y = -2.5f * num14;
				one.Y = 1f - 0.012f * num14;
			}
			else if (num < 1.1f)
			{
				text2 = "dead_point";
				float num15 = Mathf.Sin((num - 0.5f) / 0.6f * (float)Math.PI);
				num4 = num15 * 0.18f;
				zero.X = num15 * 4f;
			}
			else
			{
				float num16 = num - 1.1f;
				text2 = ((DeathEscaped || (int)(num16 / 0.13f) % 2 == 1) ? "dead_run_b" : "dead_run_a");
				float num17 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp(num16 / 1.2f, 0f, 1f));
				zero.X = DeathExitOffsetX() * num17;
				zero.Y = (0f - Mathf.Abs(Mathf.Sin(num16 * (float)Math.PI / 0.13f))) * 5f;
				num2 = Mathf.Sin(num16 * (float)Math.PI / 0.13f) * 0.012f;
			}
		}
		if (_card != null)
		{
			string trigger = _trigger;
			if (!(trigger == "Dead") && !(trigger == "Hit"))
			{
				float num18 = (float)(_time - _cardTime) / _card.Duration;
				float num19 = Mathf.Sin(Mathf.Clamp(num18, 0f, 1f) * (float)Math.PI);
				text2 = _card.Pose;
				if (text2 == "power")
				{
					weight = num18;
				}
				num6 = Mathf.SmoothStep(0.04f, 0.18f, num18) * (1f - Mathf.SmoothStep(0.75f, 0.96f, num18));
				num4 = num19 * _card.Reach;
				num5 = num19 * _card.Wing;
				zero.X += num19 * _card.Travel;
				zero.Y -= num19 * _card.Lift;
				num2 += num19 * ((_card.Style == "Claw") ? 0.05f : ((_card.Style == "Leap") ? (-0.06f) : (-0.015f)));
				num3 = Math.Max(num3, num19 * 0.13f);
				color = _card.Color;
				_spell.Progress = num18;
				_spell.QueueRedraw();
				for (int i = 0; i < _ghosts.Count; i++)
				{
					MeshInstance2D meshInstance2D = _ghosts[i];
					MeshInstance2D meshInstance2D2 = meshInstance2D;
					flag = num19 > 0.02f;
					if (flag)
					{
						trigger = _card.Style;
						bool flag2 = ((trigger == "Dash" || trigger == "Echo") ? true : false);
						flag = flag2;
					}
					meshInstance2D2.Visible = flag;
					meshInstance2D.Position = zero + new Vector2(-18 * (i + 1), 0f);
					meshInstance2D.Modulate = new Color(0.72f, 0.57f, 1f, num19 * (0.23f - (float)i * 0.07f));
				}
				if (num18 >= 1f)
				{
					_card = null;
					_spell.Progress = 1f;
					_spell.QueueRedraw();
				}
				goto IL_0888;
			}
		}
		_spell.Progress = 1f;
		_spell.QueueRedraw();
		foreach (MeshInstance2D ghost2 in _ghosts)
		{
			ghost2.Visible = false;
		}
		goto IL_0888;
		IL_0ae4:
		float currentPowerAmount;
		CurrentPowerAmount = currentPowerAmount;
		_material.SetShaderParameter("power_amount", CurrentPowerAmount);
		_hornAura.Strength = CurrentPowerAmount;
		_hornAura.Clock = (float)_time;
		_hornAura.Visible = CurrentPowerAmount > 0.001f && _mesh.Visible;
		_hornAura.QueueRedraw();
		return;
		IL_0888:
		_mesh.Position = zero;
		_mesh.Scale = one;
		_mesh.Rotation = num2;
		if (text2 != _activeBasePose && text2 != _loadedPoseTexture)
		{
			string text3 = "assets/poses/" + text2 + ".png";
			if (File.Exists(Path.Combine(Main.DirectoryPath, text3)))
			{
				_material.SetShaderParameter("pose_texture", Main.Texture(text3));
				_loadedPoseTexture = text2;
			}
		}
		_poseName = ((num6 > 0.01f) ? text2 : _activeBasePose);
		_material.SetShaderParameter("pose_mix", num6);
		_material.SetShaderParameter("clock", (float)_time);
		_material.SetShaderParameter("flash", num3);
		_material.SetShaderParameter("flash_color", color);
		_material.SetShaderParameter("motion", (!(_trigger == "Dead")) ? ((_trigger == "Hit") ? 0.25f : IdleMotionScale) : ((num >= 1.1f && !DeathEscaped) ? 0.8f : 0f));
		_material.SetShaderParameter("arm_pose", num4);
		_material.SetShaderParameter("wing_pose", num5);
		_material.SetShaderParameter("fatigue", (_activeBasePose == "tired") ? 1f : 0f);
		if (text2 == "power")
		{
			string trigger = _trigger;
			if (!(trigger == "Dead") && !(trigger == "Hit"))
			{
				currentPowerAmount = Mathf.SmoothStep(0.01f, 0.48f, weight) * (1f - Mathf.SmoothStep(0.7f, 0.99f, weight));
				goto IL_0ae4;
			}
		}
		currentPowerAmount = 0f;
		goto IL_0ae4;
	}

	private float DeathExitOffsetX()
	{
		Transform2D globalTransformWithCanvas = GetGlobalTransformWithCanvas();
		float num = globalTransformWithCanvas.X.X;
		if (Math.Abs(num) < 0.001f)
		{
			num = 1f;
		}
		return ((0f - Height * (float)_mesh.Texture.GetWidth() / (float)_mesh.Texture.GetHeight()) * Math.Abs(num) - 32f - globalTransformWithCanvas.Origin.X) / num;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Trigger, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearCardVisuals, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PreviewFrame, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "card", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "phase", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "time", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PreviewDeathFrame, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "elapsed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "time", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PreviewHitFrame, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "elapsed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "time", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PreviewIdleFrame, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "time", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DeathExitOffsetX, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Trigger && args.Count == 1)
		{
			Trigger(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearCardVisuals && args.Count == 0)
		{
			ClearCardVisuals();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PreviewFrame && args.Count == 3)
		{
			PreviewFrame(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<double>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PreviewDeathFrame && args.Count == 2)
		{
			PreviewDeathFrame(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<double>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PreviewHitFrame && args.Count == 2)
		{
			PreviewHitFrame(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<double>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PreviewIdleFrame && args.Count == 1)
		{
			PreviewIdleFrame(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DeathExitOffsetX && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(DeathExitOffsetX());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.Trigger)
		{
			return true;
		}
		if (method == MethodName.ClearCardVisuals)
		{
			return true;
		}
		if (method == MethodName.PreviewFrame)
		{
			return true;
		}
		if (method == MethodName.PreviewDeathFrame)
		{
			return true;
		}
		if (method == MethodName.PreviewHitFrame)
		{
			return true;
		}
		if (method == MethodName.PreviewIdleFrame)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.DeathExitOffsetX)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Height)
		{
			Height = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BasePose)
		{
			BasePose = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.AnchorUv)
		{
			AnchorUv = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.IdleMotionScale)
		{
			IdleMotionScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CurrentPowerAmount)
		{
			CurrentPowerAmount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HiddenBody)
		{
			HiddenBody = VariantUtils.ConvertTo<Node2D>(in value);
			return true;
		}
		if (name == PropertyName._material)
		{
			_material = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == PropertyName._time)
		{
			_time = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._triggerTime)
		{
			_triggerTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._trigger)
		{
			_trigger = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._mesh)
		{
			_mesh = VariantUtils.ConvertTo<MeshInstance2D>(in value);
			return true;
		}
		if (name == PropertyName._spell)
		{
			_spell = VariantUtils.ConvertTo<CardSpellEffect>(in value);
			return true;
		}
		if (name == PropertyName._hornAura)
		{
			_hornAura = VariantUtils.ConvertTo<HornPowerAura>(in value);
			return true;
		}
		if (name == PropertyName._cardTime)
		{
			_cardTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._poseName)
		{
			_poseName = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._loadedPoseTexture)
		{
			_loadedPoseTexture = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._activeBasePose)
		{
			_activeBasePose = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == PropertyName.Height)
		{
			from = Height;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		string from2;
		if (name == PropertyName.BasePose)
		{
			from2 = BasePose;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Vector2 from3;
		if (name == PropertyName.AnchorUv)
		{
			from3 = AnchorUv;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == PropertyName.IdleMotionScale)
		{
			from = IdleMotionScale;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.BaseTexturePath)
		{
			from2 = BaseTexturePath;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == PropertyName.DeathElapsed)
		{
			from = DeathElapsed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		bool from4;
		if (name == PropertyName.DeathEscaped)
		{
			from4 = DeathEscaped;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == PropertyName.IsPlayingHit)
		{
			from4 = IsPlayingHit;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == PropertyName.CurrentVisualOffset)
		{
			from3 = CurrentVisualOffset;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == PropertyName.CurrentVisualViewportX)
		{
			from = CurrentVisualViewportX;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.CurrentPowerAmount)
		{
			from = CurrentPowerAmount;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.CurrentWingFlapAmplitude)
		{
			from = CurrentWingFlapAmplitude;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.PowerAuraVisible)
		{
			from4 = PowerAuraVisible;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == PropertyName.CurrentBasePose)
		{
			from2 = CurrentBasePose;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == PropertyName.CurrentBaseTexturePath)
		{
			from2 = CurrentBaseTexturePath;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == PropertyName.IsTired)
		{
			from4 = IsTired;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == PropertyName.HiddenBody)
		{
			value = VariantUtils.CreateFrom<Node2D>(HiddenBody);
			return true;
		}
		if (name == PropertyName.CurrentTrigger)
		{
			from2 = CurrentTrigger;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == PropertyName.CurrentCard)
		{
			from2 = CurrentCard;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == PropertyName.CurrentPose)
		{
			from2 = CurrentPose;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == PropertyName._material)
		{
			value = VariantUtils.CreateFrom(in _material);
			return true;
		}
		if (name == PropertyName._time)
		{
			value = VariantUtils.CreateFrom(in _time);
			return true;
		}
		if (name == PropertyName._triggerTime)
		{
			value = VariantUtils.CreateFrom(in _triggerTime);
			return true;
		}
		if (name == PropertyName._trigger)
		{
			value = VariantUtils.CreateFrom(in _trigger);
			return true;
		}
		if (name == PropertyName._mesh)
		{
			value = VariantUtils.CreateFrom(in _mesh);
			return true;
		}
		if (name == PropertyName._spell)
		{
			value = VariantUtils.CreateFrom(in _spell);
			return true;
		}
		if (name == PropertyName._hornAura)
		{
			value = VariantUtils.CreateFrom(in _hornAura);
			return true;
		}
		if (name == PropertyName._cardTime)
		{
			value = VariantUtils.CreateFrom(in _cardTime);
			return true;
		}
		if (name == PropertyName._poseName)
		{
			value = VariantUtils.CreateFrom(in _poseName);
			return true;
		}
		if (name == PropertyName._loadedPoseTexture)
		{
			value = VariantUtils.CreateFrom(in _loadedPoseTexture);
			return true;
		}
		if (name == PropertyName._activeBasePose)
		{
			value = VariantUtils.CreateFrom(in _activeBasePose);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Height, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.BasePose, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.AnchorUv, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.IdleMotionScale, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.BaseTexturePath, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.DeathElapsed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DeathEscaped, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsPlayingHit, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.CurrentVisualOffset, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.CurrentVisualViewportX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.CurrentPowerAmount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.CurrentWingFlapAmplitude, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.PowerAuraVisible, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.CurrentBasePose, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.CurrentBaseTexturePath, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsTired, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.HiddenBody, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._material, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._time, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._triggerTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName._trigger, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._mesh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._spell, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._hornAura, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._cardTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName._poseName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName._loadedPoseTexture, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName._activeBasePose, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.CurrentTrigger, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.CurrentCard, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.CurrentPose, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Height, Variant.From<float>(Height));
		info.AddProperty(PropertyName.BasePose, Variant.From<string>(BasePose));
		info.AddProperty(PropertyName.AnchorUv, Variant.From<Vector2>(AnchorUv));
		info.AddProperty(PropertyName.IdleMotionScale, Variant.From<float>(IdleMotionScale));
		info.AddProperty(PropertyName.CurrentPowerAmount, Variant.From<float>(CurrentPowerAmount));
		info.AddProperty(PropertyName.HiddenBody, Variant.From<Node2D>(HiddenBody));
		info.AddProperty(PropertyName._material, Variant.From(in _material));
		info.AddProperty(PropertyName._time, Variant.From(in _time));
		info.AddProperty(PropertyName._triggerTime, Variant.From(in _triggerTime));
		info.AddProperty(PropertyName._trigger, Variant.From(in _trigger));
		info.AddProperty(PropertyName._mesh, Variant.From(in _mesh));
		info.AddProperty(PropertyName._spell, Variant.From(in _spell));
		info.AddProperty(PropertyName._hornAura, Variant.From(in _hornAura));
		info.AddProperty(PropertyName._cardTime, Variant.From(in _cardTime));
		info.AddProperty(PropertyName._poseName, Variant.From(in _poseName));
		info.AddProperty(PropertyName._loadedPoseTexture, Variant.From(in _loadedPoseTexture));
		info.AddProperty(PropertyName._activeBasePose, Variant.From(in _activeBasePose));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Height, out var value))
		{
			Height = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BasePose, out var value2))
		{
			BasePose = value2.As<string>();
		}
		if (info.TryGetProperty(PropertyName.AnchorUv, out var value3))
		{
			AnchorUv = value3.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.IdleMotionScale, out var value4))
		{
			IdleMotionScale = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CurrentPowerAmount, out var value5))
		{
			CurrentPowerAmount = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HiddenBody, out var value6))
		{
			HiddenBody = value6.As<Node2D>();
		}
		if (info.TryGetProperty(PropertyName._material, out var value7))
		{
			_material = value7.As<ShaderMaterial>();
		}
		if (info.TryGetProperty(PropertyName._time, out var value8))
		{
			_time = value8.As<double>();
		}
		if (info.TryGetProperty(PropertyName._triggerTime, out var value9))
		{
			_triggerTime = value9.As<double>();
		}
		if (info.TryGetProperty(PropertyName._trigger, out var value10))
		{
			_trigger = value10.As<string>();
		}
		if (info.TryGetProperty(PropertyName._mesh, out var value11))
		{
			_mesh = value11.As<MeshInstance2D>();
		}
		if (info.TryGetProperty(PropertyName._spell, out var value12))
		{
			_spell = value12.As<CardSpellEffect>();
		}
		if (info.TryGetProperty(PropertyName._hornAura, out var value13))
		{
			_hornAura = value13.As<HornPowerAura>();
		}
		if (info.TryGetProperty(PropertyName._cardTime, out var value14))
		{
			_cardTime = value14.As<double>();
		}
		if (info.TryGetProperty(PropertyName._poseName, out var value15))
		{
			_poseName = value15.As<string>();
		}
		if (info.TryGetProperty(PropertyName._loadedPoseTexture, out var value16))
		{
			_loadedPoseTexture = value16.As<string>();
		}
		if (info.TryGetProperty(PropertyName._activeBasePose, out var value17))
		{
			_activeBasePose = value17.As<string>();
		}
	}
}
