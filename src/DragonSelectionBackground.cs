using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace WhiteDragonDefect;

[ScriptPath("res://WhiteDragonDefect/src/DragonSelectionBackground.cs")]
public class DragonSelectionBackground : Control
{
	public new class MethodName : Control.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName PreviewFrame = "PreviewFrame";

		public new static readonly StringName _Draw = "_Draw";

		public static readonly StringName DrawMoonlitParticles = "DrawMoonlitParticles";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName SceneTime = "SceneTime";

		public static readonly StringName BackgroundSceneNode = "BackgroundSceneNode";

		public static readonly StringName ShowAtmosphere = "ShowAtmosphere";

		public static readonly StringName _puppet = "_puppet";

		public static readonly StringName _backgroundScene = "_backgroundScene";

		public static readonly StringName _sceneMaterial = "_sceneMaterial";

		public static readonly StringName _time = "_time";

		public static readonly StringName _showAtmosphere = "_showAtmosphere";
	}

	public new class SignalName : Control.SignalName
	{
	}

	private DragonPuppet _puppet;

	private TextureRect _backgroundScene;

	private ShaderMaterial _sceneMaterial;

	private double _time;

	private bool _showAtmosphere = true;

	private const string SceneShader = "shader_type canvas_item;\nrender_mode unshaded;\nuniform float clock = 0.0;\n\nfloat ellipse(vec2 p, vec2 center, vec2 radius) {\n    return length((p - center) / radius);\n}\nfloat band(float p, float start, float end, float feather) {\n    return smoothstep(start - feather, start + feather, p)\n        * (1.0 - smoothstep(end - feather, end + feather, p));\n}\nvoid fragment() {\n    vec2 uv = UV;\n    float moon_dist = ellipse(uv, vec2(0.715, 0.20), vec2(0.115, 0.178));\n    float moon_guard = smoothstep(0.94, 1.25, moon_dist);\n    float sky = (1.0 - smoothstep(0.245, 0.285, uv.y))\n        * (1.0 - smoothstep(0.78, 0.83, uv.x)) * moon_guard;\n    vec2 cloud_flow = vec2(\n        0.0075 * sin(clock * 0.32 + uv.y * 7.0),\n        0.0020 * sin(clock * 0.25 + uv.x * 9.0));\n\n    float waterfall = band(uv.x, 0.571, 0.674, 0.006)\n        * band(uv.y, 0.479, 0.572, 0.009);\n    float mist = band(uv.x, 0.468, 0.715, 0.025)\n        * band(uv.y, 0.548, 0.611, 0.018);\n    vec2 sample_uv = uv + cloud_flow * sky;\n    sample_uv.y += waterfall * 0.0032 * sin(uv.y * 72.0 - clock * 2.5);\n    sample_uv.x += mist * 0.0024 * sin(clock * 0.58 + uv.y * 25.0);\n    vec4 base = texture(TEXTURE, clamp(sample_uv, vec2(0.001), vec2(0.999)));\n    float luminance = dot(base.rgb, vec3(0.2126, 0.7152, 0.0722));\n\n    float moon_glow = exp(-moon_dist * moon_dist * 0.68)\n        * (1.0 - smoothstep(0.80, 0.87, uv.x));\n    float breathing = sin(clock * 0.62);\n    base.rgb *= 1.0 + moon_glow * breathing * 0.035;\n\n    // Luminance masking illuminates reflections without moving tile edges.\n    float floor_mask = smoothstep(0.735, 0.82, uv.y)\n        * smoothstep(0.46, 0.59, uv.x);\n    float reflection = smoothstep(0.40, 0.86, luminance) * floor_mask;\n    float ripple = sin(uv.y * 148.0 - clock * 2.15\n        + sin(uv.x * 17.0 + clock * 0.31) * 1.6);\n    float shimmer = sin(uv.y * 63.0 + uv.x * 22.0 - clock * 1.15);\n    base.rgb += vec3(0.85, 0.78, 1.0) * reflection\n        * (ripple * 0.039 + shimmer * 0.017);\n\n    float crystal = band(uv.x, 0.879, 0.953, 0.010)\n        * band(uv.y, 0.420, 0.505, 0.009)\n        * smoothstep(0.52, 0.87, luminance);\n    base.rgb += vec3(0.73, 0.58, 1.0) * crystal\n        * (0.018 + 0.018 * sin(clock * 1.32));\n    float star = sky * smoothstep(0.65, 0.91, luminance);\n    base.rgb += vec3(0.78, 0.83, 1.0) * star\n        * sin(clock * 1.6 + uv.x * 43.0 + uv.y * 71.0) * 0.025;\n    COLOR = vec4(clamp(base.rgb, vec3(0.0), vec3(1.0)), base.a);\n}";

	public double SceneTime => _time;

	public TextureRect BackgroundSceneNode => _backgroundScene;

	public bool ShowAtmosphere
	{
		get
		{
			return _showAtmosphere;
		}
		set
		{
			_showAtmosphere = value;
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		_sceneMaterial = new ShaderMaterial
		{
			Shader = new Shader
			{
				Code = "shader_type canvas_item;\nrender_mode unshaded;\nuniform float clock = 0.0;\n\nfloat ellipse(vec2 p, vec2 center, vec2 radius) {\n    return length((p - center) / radius);\n}\nfloat band(float p, float start, float end, float feather) {\n    return smoothstep(start - feather, start + feather, p)\n        * (1.0 - smoothstep(end - feather, end + feather, p));\n}\nvoid fragment() {\n    vec2 uv = UV;\n    float moon_dist = ellipse(uv, vec2(0.715, 0.20), vec2(0.115, 0.178));\n    float moon_guard = smoothstep(0.94, 1.25, moon_dist);\n    float sky = (1.0 - smoothstep(0.245, 0.285, uv.y))\n        * (1.0 - smoothstep(0.78, 0.83, uv.x)) * moon_guard;\n    vec2 cloud_flow = vec2(\n        0.0075 * sin(clock * 0.32 + uv.y * 7.0),\n        0.0020 * sin(clock * 0.25 + uv.x * 9.0));\n\n    float waterfall = band(uv.x, 0.571, 0.674, 0.006)\n        * band(uv.y, 0.479, 0.572, 0.009);\n    float mist = band(uv.x, 0.468, 0.715, 0.025)\n        * band(uv.y, 0.548, 0.611, 0.018);\n    vec2 sample_uv = uv + cloud_flow * sky;\n    sample_uv.y += waterfall * 0.0032 * sin(uv.y * 72.0 - clock * 2.5);\n    sample_uv.x += mist * 0.0024 * sin(clock * 0.58 + uv.y * 25.0);\n    vec4 base = texture(TEXTURE, clamp(sample_uv, vec2(0.001), vec2(0.999)));\n    float luminance = dot(base.rgb, vec3(0.2126, 0.7152, 0.0722));\n\n    float moon_glow = exp(-moon_dist * moon_dist * 0.68)\n        * (1.0 - smoothstep(0.80, 0.87, uv.x));\n    float breathing = sin(clock * 0.62);\n    base.rgb *= 1.0 + moon_glow * breathing * 0.035;\n\n    // Luminance masking illuminates reflections without moving tile edges.\n    float floor_mask = smoothstep(0.735, 0.82, uv.y)\n        * smoothstep(0.46, 0.59, uv.x);\n    float reflection = smoothstep(0.40, 0.86, luminance) * floor_mask;\n    float ripple = sin(uv.y * 148.0 - clock * 2.15\n        + sin(uv.x * 17.0 + clock * 0.31) * 1.6);\n    float shimmer = sin(uv.y * 63.0 + uv.x * 22.0 - clock * 1.15);\n    base.rgb += vec3(0.85, 0.78, 1.0) * reflection\n        * (ripple * 0.039 + shimmer * 0.017);\n\n    float crystal = band(uv.x, 0.879, 0.953, 0.010)\n        * band(uv.y, 0.420, 0.505, 0.009)\n        * smoothstep(0.52, 0.87, luminance);\n    base.rgb += vec3(0.73, 0.58, 1.0) * crystal\n        * (0.018 + 0.018 * sin(clock * 1.32));\n    float star = sky * smoothstep(0.65, 0.91, luminance);\n    base.rgb += vec3(0.78, 0.83, 1.0) * star\n        * sin(clock * 1.6 + uv.x * 43.0 + uv.y * 71.0) * 0.025;\n    COLOR = vec4(clamp(base.rgb, vec3(0.0), vec3(1.0)), base.a);\n}"
			}
		};
		_backgroundScene = new TextureRect
		{
			Name = "DynamicTerrace",
			Texture = Main.Texture("assets/selection_bg.png"),
			Material = _sceneMaterial,
			MouseFilter = MouseFilterEnum.Ignore,
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.Scale,
			ShowBehindParent = true
		};
		AddChild(_backgroundScene, forceReadableName: false, InternalMode.Disabled);
		_backgroundScene.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		_puppet = new DragonPuppet
		{
			Name = "SelectionDragon",
			Height = 820f
		};
		AddChild(_puppet, forceReadableName: false, InternalMode.Disabled);
		_Process(0.0);
	}

	public override void _Process(double delta)
	{
		_time += delta;
		Vector2 size = GetViewportRect().Size;
		base.Position = ((base.TopLevel || !(GetParent() is CanvasItem canvasItem)) ? Vector2.Zero : (canvasItem.GetGlobalTransformWithCanvas().AffineInverse() * Vector2.Zero));
		base.Size = size;
		_backgroundScene.Size = size;
		_sceneMaterial.SetShaderParameter("clock", (float)_time);
		float val = size.X / 1920f;
		float val2 = size.Y / 1080f;
		_puppet.Position = new Vector2(size.X * 0.67f, size.Y * 0.935f);
		_puppet.Scale = Vector2.One * Math.Min(val, val2);
		QueueRedraw();
	}

	public void PreviewFrame(double time)
	{
		_time = time;
		_Process(0.0);
		_puppet.PreviewIdleFrame(time);
	}

	public override void _Draw()
	{
		Vector2 size = GetViewportRect().Size;
		if (_showAtmosphere)
		{
			Vector2 center = new Vector2(size.X * 0.66f, size.Y * 0.4f);
			for (int i = 0; i < 3; i++)
			{
				float radius = (float)(175 + i * 23) * size.Y / 1080f;
				DrawArc(center, radius, (float)_time * 0.055f + (float)i * 0.9f, (float)_time * 0.055f + (float)i * 0.9f + 5.4035397f, 96, new Color(0.69f, 0.54f, 0.95f, 0.1f - (float)i * 0.018f), 1.4f, antialiased: true);
			}
			for (int j = 0; j < 56; j++)
			{
				float num = (float)j * 2.399963f;
				float num2 = 0.46f + 0.53f * ((float)(j * 37 % 101) / 101f);
				float num3 = ((float)(j * 29 % 97) / 97f + (float)_time * (0.008f + (float)(j % 3) * 0.002f)) % 1f;
				Vector2 position = new Vector2(num2 * size.X + Mathf.Sin((float)_time * 0.22f + num) * 10f, (1f - num3) * size.Y);
				float a = 0.18f + 0.22f * (1f + Mathf.Sin((float)_time * 0.65f + num)) * 0.5f;
				DrawCircle(position, 1f + (float)(j % 3) * 0.6f, new Color(0.85f, 0.77f, 1f, a));
			}
			DrawMoonlitParticles(size);
		}
	}

	private void DrawMoonlitParticles(Vector2 size)
	{
		float num = (float)_time;
		float num2 = size.Y / 1080f;
		for (int i = 0; i < 36; i++)
		{
			float num3 = (float)i * 2.399963f;
			float num4 = Mathf.PosMod((float)i * 0.137f + num * (0.022f + (float)(i % 4) * 0.003f), 1f);
			Vector2 vector = new Vector2(0.46f + 0.51f * ((float)(i * 43 % 103) / 103f) + Mathf.Sin(num * 0.37f + num3) * 0.006f, 0.82f - num4 * 0.75f);
			if (ClearOfPortraits(vector))
			{
				Vector2 position = vector * size;
				float num5 = Mathf.Sin(num4 * (float)Math.PI) * (0.68f + 0.32f * Mathf.Sin(num * 0.9f + num3));
				float num6 = (2.3f + (float)(i % 3) * 0.7f) * num2;
				DrawCircle(position, num6 * 2.8f, new Color(0.69f, 0.45f, 1f, num5 * 0.045f));
				DrawCircle(position, num6 * 1.5f, new Color(0.85f, 0.72f, 1f, num5 * 0.13f));
				DrawCircle(position, num6 * 0.5f, new Color(0.98f, 0.94f, 1f, num5 * 0.68f));
			}
		}
		for (int j = 0; j < 18; j++)
		{
			float num7 = (float)j * 2.399963f;
			Vector2 vector2 = new Vector2(0.48f + 0.49f * ((float)(j * 31 % 97) / 97f), 0.11f + 0.63f * ((float)(j * 47 % 101) / 101f)) * size + new Vector2(Mathf.Sin(num * 0.24f + num7), Mathf.Cos(num * 0.31f + num7)) * 5f * num2;
			float num8 = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(num * 0.85f + num7), 5f);
			float num9 = (3.4f + (float)(j % 4) * 0.8f) * num2;
			DrawCircle(vector2, num9 * 1.6f, new Color(0.75f, 0.55f, 1f, num8 * 0.1f));
			Color color = new Color(0.98f, 0.94f, 1f, num8 * 0.8f);
			DrawLine(vector2 - Vector2.Right * num9, vector2 + Vector2.Right * num9, color, num2, antialiased: true);
			DrawLine(vector2 - Vector2.Down * num9 * 1.3f, vector2 + Vector2.Down * num9 * 1.3f, color, num2, antialiased: true);
			DrawCircle(vector2, 1.2f * num2, color);
		}
		for (int k = 0; k < 12; k++)
		{
			float num10 = (float)k * 2.399963f;
			float num11 = Mathf.PosMod((float)k * 0.183f + num * (0.028f + (float)(k % 3) * 0.004f), 1f);
			Vector2 vector3 = new Vector2(0.48f + 0.48f * ((float)(k * 37 % 89) / 89f) + Mathf.Sin(num * 0.4f + num10) * 0.009f, 0.88f - num11 * 0.64f);
			if (ClearOfPortraits(vector3))
			{
				Vector2 vector4 = vector3 * size;
				float num12 = (2.1f + (float)(k % 3) * 0.6f) * num2;
				float angle = Mathf.Sin(num * 0.55f + num10) * 0.45f;
				Vector2[] array = new Vector2[4]
				{
					new Vector2(0f, (0f - num12) * 2.2f),
					new Vector2(num12, 0f),
					new Vector2(0f, num12 * 2.2f),
					new Vector2(0f - num12, 0f)
				};
				for (int l = 0; l < array.Length; l++)
				{
					array[l] = vector4 + array[l].Rotated(angle);
				}
				float num13 = Mathf.Sin(num11 * (float)Math.PI) * 0.45f;
				DrawCircle(vector4, num12 * 2.7f, new Color(0.73f, 0.51f, 1f, num13 * 0.12f));
				DrawColoredPolygon(array, new Color(0.84f, 0.73f, 1f, num13));
				DrawLine(array[0], array[2], new Color(0.99f, 0.96f, 1f, num13 * 1.2f), num2, antialiased: true);
			}
		}
		static bool ClearOfPortraits(Vector2 uv)
		{
			if (!(uv.Y < 0.79f))
			{
				return uv.X > 0.73f;
			}
			return true;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PreviewFrame, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "time", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Draw, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DrawMoonlitParticles, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PreviewFrame && args.Count == 1)
		{
			PreviewFrame(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Draw && args.Count == 0)
		{
			_Draw();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DrawMoonlitParticles && args.Count == 1)
		{
			DrawMoonlitParticles(VariantUtils.ConvertTo<Vector2>(in args[0]));
			ret = default(godot_variant);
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
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.PreviewFrame)
		{
			return true;
		}
		if (method == MethodName._Draw)
		{
			return true;
		}
		if (method == MethodName.DrawMoonlitParticles)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ShowAtmosphere)
		{
			ShowAtmosphere = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._puppet)
		{
			_puppet = VariantUtils.ConvertTo<DragonPuppet>(in value);
			return true;
		}
		if (name == PropertyName._backgroundScene)
		{
			_backgroundScene = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName._sceneMaterial)
		{
			_sceneMaterial = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == PropertyName._time)
		{
			_time = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._showAtmosphere)
		{
			_showAtmosphere = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SceneTime)
		{
			value = VariantUtils.CreateFrom<double>(SceneTime);
			return true;
		}
		if (name == PropertyName.BackgroundSceneNode)
		{
			value = VariantUtils.CreateFrom<TextureRect>(BackgroundSceneNode);
			return true;
		}
		if (name == PropertyName.ShowAtmosphere)
		{
			value = VariantUtils.CreateFrom<bool>(ShowAtmosphere);
			return true;
		}
		if (name == PropertyName._puppet)
		{
			value = VariantUtils.CreateFrom(in _puppet);
			return true;
		}
		if (name == PropertyName._backgroundScene)
		{
			value = VariantUtils.CreateFrom(in _backgroundScene);
			return true;
		}
		if (name == PropertyName._sceneMaterial)
		{
			value = VariantUtils.CreateFrom(in _sceneMaterial);
			return true;
		}
		if (name == PropertyName._time)
		{
			value = VariantUtils.CreateFrom(in _time);
			return true;
		}
		if (name == PropertyName._showAtmosphere)
		{
			value = VariantUtils.CreateFrom(in _showAtmosphere);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName._puppet, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._backgroundScene, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._sceneMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._time, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._showAtmosphere, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.SceneTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.BackgroundSceneNode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowAtmosphere, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ShowAtmosphere, Variant.From<bool>(ShowAtmosphere));
		info.AddProperty(PropertyName._puppet, Variant.From(in _puppet));
		info.AddProperty(PropertyName._backgroundScene, Variant.From(in _backgroundScene));
		info.AddProperty(PropertyName._sceneMaterial, Variant.From(in _sceneMaterial));
		info.AddProperty(PropertyName._time, Variant.From(in _time));
		info.AddProperty(PropertyName._showAtmosphere, Variant.From(in _showAtmosphere));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ShowAtmosphere, out var value))
		{
			ShowAtmosphere = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._puppet, out var value2))
		{
			_puppet = value2.As<DragonPuppet>();
		}
		if (info.TryGetProperty(PropertyName._backgroundScene, out var value3))
		{
			_backgroundScene = value3.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName._sceneMaterial, out var value4))
		{
			_sceneMaterial = value4.As<ShaderMaterial>();
		}
		if (info.TryGetProperty(PropertyName._time, out var value5))
		{
			_time = value5.As<double>();
		}
		if (info.TryGetProperty(PropertyName._showAtmosphere, out var value6))
		{
			_showAtmosphere = value6.As<bool>();
		}
	}
}
