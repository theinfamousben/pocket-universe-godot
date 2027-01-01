using System.Collections.Generic;
using System.Linq;
using Godot;
using Node = PocketUniverse.Scripts.Nodes.Node;
using Resource = PocketUniverse.Types.Resource;

namespace PocketUniverse.Scripts;

public partial class Main : Node2D
{
	public static double Energy;
	public static List<Generator> Generators = [];
	public static List<Nodes.Node> Nodes = [];
	public static string SelectedNode = "none";

	[Export] private double _startingEnergy = 100;
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		SelectedNode = "none";
		Energy = _startingEnergy;
		
		GetNode<CanvasLayer>("CanvasLayer").Show();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		foreach (Generator generator in Generators)
		{
			generator.RefreshTimer(delta);
		}
	}

	public static void AddResource(double amount, Resource resource)
	{
		switch (resource)
		{
			case Resource.Energy:
			{
				Energy += amount;
				break;
			}
			default:
			{
				GD.PrintErr($"Unknown Resource: {resource}");
				break;
			}
		}
	}

	public static void SubtractResource(double amount, Resource resource)
	{
		switch (resource)
		{
			case Resource.Energy:
			{
				Energy -= amount;
				break;
			}
			default:
			{
				GD.PrintErr($"Unknown Resource: {resource}");
				break;
			}
		}
	}

	public static Generator FindGenerator(string id) => Generators.Find(g => g.Id == id);
	public static Node FindNodeById(string id) => Nodes.Find(n => n.Id == id);

	public TNode ResolveNode<TNode>(string id) where TNode : Godot.Node => GetNode<TNode>(id);
	public TNode ResolveNodeAbsolute<TNode>(string id) where TNode : Godot.Node => GetNode<TNode>($"/root/{id}");

	public static void AddGenerator(Generator generator)
	{
		Generators ??= [];
		Generators.Add(generator);
		
		Generators[^1].Init();
	}

	public static void SetSelectedNode(string id) => SelectedNode = id;

	public static void RegisterNode(Node node)
	{
		Nodes ??= [];
		Nodes.Add(node);
	}
}