using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace WhiteDragonDefect;

[ScriptPath("res://WhiteDragonDefect/src/HornPowerAura.cs")]
public class HornPowerAura : Node2D
{
	public new class MethodName : Node2D.MethodName
	{
		public new static readonly StringName _Draw = "_Draw";
	}

	public new class PropertyName : Node2D.PropertyName
	{
		public static readonly StringName Height = "Height";

		public static readonly StringName AnchorUv = "AnchorUv";

		public static readonly StringName TextureAspect = "TextureAspect";

		public static readonly StringName Strength = "Strength";

		public static readonly StringName Clock = "Clock";
	}

	public new class SignalName : Node2D.SignalName
	{
	}

	public float Height { get; set; } = 310f;

	public Vector2 AnchorUv { get; set; } = new Vector2(0.54f, 0.985f);

	public float TextureAspect { get; set; } = 2f / 3f;

	public float Strength { get; set; }

	public float Clock { get; set; }

	public override void _Draw()
	{
		if (Strength <= 0.001f)
		{
			return;
		}
		float num = Height / 310f;
		Vector2[] array = new Vector2[2]
		{
			new Vector2(0.52f, 0.065f),
			new Vector2(0.62f, 0.065f)
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector2 vector = array[i];
			Vector2 vector2 = new Vector2((vector.X - AnchorUv.X) * Height * TextureAspect, (vector.Y - AnchorUv.Y) * Height);
			vector2.Y -= 16f * num;
			Color color = new Color(0.68f, 0.38f, 1f, Strength * 0.85f);
			Color color2 = new Color(0.76f, 0.52f, 1f, Strength * 0.25f);
			Color color3 = new Color(0.98f, 0.94f, 1f, Strength * 0.95f);
			float num2 = (8f + Strength * 5f) * num;
			Color color4 = color2;
			color4.A *= 0.32f;
			DrawCircle(vector2, num2 * 1.65f, color4);
			Color color5 = color2;
			color5.A *= 0.6f;
			DrawCircle(vector2, num2 * 1.3f, color5);
			DrawCircle(vector2, num2, color2);
			DrawArc(vector2, num2, Clock * 0.7f + (float)i, Clock * 0.7f + (float)i + 5.6548667f, 48, color, 2.2f * num, antialiased: true);
			DrawArc(vector2, num2 * 0.62f, 0f - Clock + (float)i, 0f - Clock + (float)i + 4.9008846f, 32, color3, 1.3f * num, antialiased: true);
			DrawCircle(vector2, (1.6f + Strength * 0.9f) * num, color3);
			for (int j = 0; j < 7; j++)
			{
				Vector2 vector3 = Vector2.FromAngle(Clock * 1.8f + (float)j * ((float)Math.PI * 2f) / 7f + (float)i);
				Vector2 vector4 = vector2 + vector3 * (num2 + (float)(j % 3 + 1) * 2f * num);
				Color color6 = color3;
				color6.A *= 0.4f + 0.6f * (0.5f + 0.5f * Mathf.Sin(Clock * 3f + (float)j));
				DrawLine(vector4 - vector3 * num, vector4 + vector3 * num, color6, num, antialiased: true);
			}
			for (int k = 0; k < 3; k++)
			{
				float num3 = Mathf.PosMod(Clock * 1.5f + (float)k / 3f + (float)i * 0.15f, 1f);
				Vector2 vector5 = vector2 + new Vector2((float)(k - 1) * 4f * num, 0f - (num2 + num3 * 13f * num));
				Color color7 = color3;
				color7.A *= 1f - num3;
				DrawLine(vector5 + new Vector2(-1.5f, 2f) * num, vector5, color7, 1.4f * num, antialiased: true);
				DrawLine(vector5, vector5 + new Vector2(1f, -3f) * num, color7, 1.4f * num, antialiased: true);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName._Draw, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Draw && args.Count == 0)
		{
			_Draw();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Draw)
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
		if (name == PropertyName.AnchorUv)
		{
			AnchorUv = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.TextureAspect)
		{
			TextureAspect = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Strength)
		{
			Strength = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Clock)
		{
			Clock = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.AnchorUv)
		{
			value = VariantUtils.CreateFrom<Vector2>(AnchorUv);
			return true;
		}
		if (name == PropertyName.TextureAspect)
		{
			from = TextureAspect;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.Strength)
		{
			from = Strength;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.Clock)
		{
			from = Clock;
			value = VariantUtils.CreateFrom(in from);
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
			new PropertyInfo(Variant.Type.Vector2, PropertyName.AnchorUv, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.TextureAspect, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.Strength, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.Clock, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Height, Variant.From<float>(Height));
		info.AddProperty(PropertyName.AnchorUv, Variant.From<Vector2>(AnchorUv));
		info.AddProperty(PropertyName.TextureAspect, Variant.From<float>(TextureAspect));
		info.AddProperty(PropertyName.Strength, Variant.From<float>(Strength));
		info.AddProperty(PropertyName.Clock, Variant.From<float>(Clock));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Height, out var value))
		{
			Height = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AnchorUv, out var value2))
		{
			AnchorUv = value2.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.TextureAspect, out var value3))
		{
			TextureAspect = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Strength, out var value4))
		{
			Strength = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Clock, out var value5))
		{
			Clock = value5.As<float>();
		}
	}
}
