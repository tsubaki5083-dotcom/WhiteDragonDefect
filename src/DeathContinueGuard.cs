using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using MegaCrit.Sts2.Core.Nodes.Screens.GameOverScreen;

namespace WhiteDragonDefect;

public class DeathContinueGuard : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Process = "_Process";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Screen = "Screen";

		public static readonly StringName _blocked = "_blocked";
	}

	public new class SignalName : Node.SignalName
	{
	}

	private bool _blocked;

	public NGameOverScreen Screen { get; set; }

	public override void _Process(double delta)
	{
		if (!GodotObject.IsInstanceValid(Screen) || !Screen.IsInsideTree())
		{
			QueueFree();
			return;
		}
		NGameOverContinueButton nodeOrNull = Screen.GetNodeOrNull<NGameOverContinueButton>("%ContinueButton");
		if (nodeOrNull == null)
		{
			QueueFree();
			return;
		}
		DragonPuppet dragonPuppet = Main.LocalDeathPuppet(Screen);
		if (dragonPuppet != null && !dragonPuppet.DeathEscaped)
		{
			nodeOrNull.Disable();
			_blocked = true;
			return;
		}
		if (_blocked)
		{
			nodeOrNull.Enable();
		}
		QueueFree();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Process)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Screen)
		{
			Screen = VariantUtils.ConvertTo<NGameOverScreen>(in value);
			return true;
		}
		if (name == PropertyName._blocked)
		{
			_blocked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Screen)
		{
			value = VariantUtils.CreateFrom<NGameOverScreen>(Screen);
			return true;
		}
		if (name == PropertyName._blocked)
		{
			value = VariantUtils.CreateFrom(in _blocked);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Screen, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._blocked, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Screen, Variant.From<NGameOverScreen>(Screen));
		info.AddProperty(PropertyName._blocked, Variant.From(in _blocked));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Screen, out var value))
		{
			Screen = value.As<NGameOverScreen>();
		}
		if (info.TryGetProperty(PropertyName._blocked, out var value2))
		{
			_blocked = value2.As<bool>();
		}
	}
}
