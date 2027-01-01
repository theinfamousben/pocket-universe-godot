using Godot;

namespace PocketUniverse.Scripts.UI;

public partial class Hud : Control
{
	public static RichTextLabel EnergyLabel;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		EnergyLabel = GetNode<RichTextLabel>("PanelContainer/HBoxContainer/Left/MarginContainer/Panel/EnergyText");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		UpdateHud();
	}

	public static void UpdateHud()
	{
		EnergyLabel.Text = FormatEnergy(Main.Energy);
	}
	

	public static string FormatEnergy(double energy) => $"Energy: {energy:F2}";
}