using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace WhiteDragonDefect;

public class CardSpellEffect : Node2D
{
	public new class MethodName : Node2D.MethodName
	{
		public new static readonly StringName _Draw = "_Draw";
	}

	public new class PropertyName : Node2D.PropertyName
	{
		public static readonly StringName Progress = "Progress";
	}

	public new class SignalName : Node2D.SignalName
	{
	}

	public CardMotion Motion { get; set; } = CardMotion.For("Zap");

	public float Progress { get; set; }

	public override void _Draw()
	{
		float num = Mathf.Clamp(Progress, 0f, 1f);
		float num2 = Mathf.Sin(num * (float)Math.PI) * 0.68f;
		if (num2 < 0.001f)
		{
			return;
		}
		Color color = Motion.Color;
		color.A = num2;
		Color color2 = color;
		color2.A *= 0.15f;
		Vector2 hand = new Vector2(82f, -222f);
		Vector2 center = new Vector2(0f, -168f);
		string style = Motion.Style;
		if (style == null)
		{
			return;
		}
		int num3;
		int m;
		Vector2[] array;
		switch (style.Length)
		{
		default:
			return;
		case 6:
		{
			char c = style[1];
			if (c != 'h')
			{
				if (c != 'l')
				{
					if (c != 't' || !(style == "Strike"))
					{
						return;
					}
					goto IL_034d;
				}
				if (!(style == "Plasma"))
				{
					return;
				}
				goto IL_0734;
			}
			if (!(style == "Shield"))
			{
				return;
			}
			goto IL_02d3;
		}
		case 4:
			switch (style[3])
			{
			case 'w':
				break;
			case 'm':
				goto IL_01d9;
			case 'k':
				goto IL_01eb;
			case 'p':
				if (!(style == "Leap"))
				{
					return;
				}
				goto IL_0995;
			case 'h':
				if (!(style == "Dash"))
				{
					return;
				}
				goto IL_0995;
			case 'o':
				goto IL_0221;
			default:
				return;
				IL_0995:
				DrawArc(new Vector2(0f, -7f), 60f + num * 35f, 0.2f, 2.9415927f, 40, color, 2f, antialiased: true);
				return;
			}
			if (!(style == "Claw"))
			{
				return;
			}
			goto IL_034d;
		case 5:
		{
			char c = style[3];
			if ((uint)c <= 105u)
			{
				if (c != 'c')
				{
					switch (c)
					{
					default:
						return;
					case 'd':
						if (style == "Cards")
						{
							for (int i = 0; i < Motion.Pulses; i++)
							{
								float angle = -0.8f + (float)i * 0.45f + num * 0.5f;
								Vector2 vector = center + Vector2.FromAngle(angle) * 108f;
								Rect2 rect = new Rect2(vector - new Vector2(9f, 14f), new Vector2(18f, 28f));
								DrawRect(rect, color2);
								DrawRect(rect, color, filled: false, 1.5f);
								DrawLine(vector + new Vector2(-5f, -7f), vector + new Vector2(5f, 6f), color, 1f, antialiased: true);
							}
						}
						return;
					case 'i':
						break;
					}
					if (!(style == "Orbit"))
					{
						return;
					}
					goto IL_0734;
				}
				if (!(style == "Lance"))
				{
					return;
				}
				goto IL_040b;
			}
			if (c != 'k')
			{
				if (c != 's')
				{
					if (c != 'u' || !(style == "Focus"))
					{
						return;
					}
					break;
				}
				switch (style)
				{
				default:
					return;
				case "Slash":
					break;
				case "Frost":
					goto IL_05a8;
				case "Glass":
				{
					for (int j = 0; j < 7; j++)
					{
						Vector2 vector2 = hand + Vector2.FromAngle((float)j * ((float)Math.PI * 2f) / 7f + num) * 33f;
						Vector2[] points = new Vector2[5]
						{
							vector2 + new Vector2(0f, -9f),
							vector2 + new Vector2(5f, 0f),
							vector2 + new Vector2(0f, 9f),
							vector2 + new Vector2(-5f, 0f),
							vector2 + new Vector2(0f, -9f)
						};
						DrawPolyline(points, color, 1.3f, antialiased: true);
					}
					return;
				}
				}
				goto IL_034d;
			}
			if (style == "Smoke")
			{
				for (int k = 0; k < 8; k++)
				{
					DrawCircle(hand + new Vector2(k * 5, (0f - num) * 70f - (float)(k * 8)), 9 + k * 2, color2);
				}
			}
			return;
		}
		case 7:
			if (!(style == "Retreat"))
			{
				return;
			}
			goto IL_02d3;
		case 9:
			if (!(style == "Lightning"))
			{
				return;
			}
			goto IL_0734;
		case 8:
			return;
			IL_0734:
			for (int l = 0; l < Motion.Pulses; l++)
			{
				float angle2 = (float)l * ((float)Math.PI * 2f) / (float)Motion.Pulses + num * 1.1f;
				Vector2 vector3 = ((Motion.Pulses == 1) ? (hand + new Vector2(8f, -6f)) : (center + Vector2.FromAngle(angle2) * 98f));
				Color color3 = color;
				bool flag;
				switch (Motion.Card)
				{
				case "Rainbow":
				case "Chaos":
				case "Barrage":
				case "Synchronize":
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				if (flag)
				{
					color3 = (new Color[5]
					{
						new Color("9ccfff"),
						new Color("8ee7ff"),
						new Color("9d61dc"),
						new Color("ffd477"),
						new Color("e7c9ff")
					})[l % 5];
					color3.A = num2;
				}
				DrawCircle(vector3, 13f, color2);
				DrawArc(vector3, 12f, 0f, (float)Math.PI * 2f, 32, color3, 1.7f, antialiased: true);
				if (Motion.Style == "Lightning")
				{
					DrawPolyline(new Vector2[4]
					{
						vector3 + new Vector2(-4f, -8f),
						vector3 + new Vector2(2f, -1f),
						vector3 + new Vector2(-2f, 1f),
						vector3 + new Vector2(4f, 9f)
					}, color3, 1.8f, antialiased: true);
				}
			}
			return;
			IL_034d:
			num3 = ((Motion.Style == "Claw") ? 5 : ((!(Motion.Card == "Uproar")) ? 1 : 2));
			for (m = 0; m < num3; m++)
			{
				Vector2[] points2 = Enumerable.Range(0, 18).Select(delegate(int num8)
				{
					float num7 = (float)num8 / 17f;
					return hand + new Vector2(8f + num7 * 88f, (num7 - 0.5f) * (float)((Motion.Style == "Slash") ? 135 : 74) + (float)(m * 7) + Mathf.Sin(num7 * (float)Math.PI) * -15f);
				}).ToArray();
				DrawPolyline(points2, color, (Motion.Style == "Claw") ? 1.8f : 4f, antialiased: true);
			}
			return;
			IL_01eb:
			if (!(style == "Dark"))
			{
				return;
			}
			goto IL_0734;
			IL_0221:
			if (!(style == "Echo"))
			{
				return;
			}
			break;
			IL_01d9:
			if (!(style == "Beam"))
			{
				return;
			}
			goto IL_040b;
			IL_02d3:
			array = (from num7 in Enumerable.Range(0, 6)
				select center + Vector2.FromAngle((float)num7 * ((float)Math.PI * 2f) / 6f + (float)Math.PI / 6f) * 81f).ToArray();
			DrawColoredPolygon(array, color2);
			DrawPolyline(array.Append(array[0]).ToArray(), color, 2.2f, antialiased: true);
			DrawArc(center, 60f + num * 8f, 0f, (float)Math.PI * 2f, 64, color2, 4f, antialiased: true);
			return;
			IL_040b:
			for (int num4 = 0; num4 < Motion.Pulses; num4++)
			{
				Vector2 to = hand + new Vector2(135f + num * 90f, ((float)num4 - (float)(Motion.Pulses - 1) * 0.5f) * 15f);
				DrawLine(hand, to, color2, (Motion.Card == "Hyperbeam") ? 24 : 10, antialiased: true);
				DrawLine(hand, to, color, (Motion.Style == "Lance") ? 4f : 2.4f, antialiased: true);
			}
			return;
			IL_05a8:
			for (int num5 = 0; num5 < 10; num5++)
			{
				Vector2 vector4 = center + Vector2.FromAngle((float)num5 * 2.399f + num * 0.4f) * (45 + num5 % 3 * 22);
				for (int num6 = 0; num6 < 3; num6++)
				{
					Vector2 vector5 = Vector2.FromAngle((float)num6 * (float)Math.PI / 3f) * (6 + num5 % 3);
					DrawLine(vector4 - vector5, vector4 + vector5, color, 1.3f, antialiased: true);
				}
			}
			break;
		}
		DrawArc(center, 66f + num * 12f, num, num + 5.340708f, 64, color, 1.5f, antialiased: true);
		DrawArc(center, 48f + num * 8f, 0f - num, 0f - num + (float)Math.PI * 2f, 64, color2, 4f, antialiased: true);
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
		if (name == PropertyName.Progress)
		{
			Progress = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Progress)
		{
			value = VariantUtils.CreateFrom<float>(Progress);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Progress, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Progress, Variant.From<float>(Progress));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Progress, out var value))
		{
			Progress = value.As<float>();
		}
	}
}
