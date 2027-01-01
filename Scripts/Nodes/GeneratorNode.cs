using System.Collections.Generic;
using Godot;
using PocketUniverse.Types;
using Resource = PocketUniverse.Types.Resource;

namespace PocketUniverse.Scripts.Nodes;

public partial class GeneratorNode : Node
{
    [Export] public double BaseResourceToGenerate { get; set; }
    [Export] public Resource Resource { get; set; }
    [Export] public double BaseTimeout { get; set; }
    [Export] public double EnergyCost { get; set; }
    public List<string> AssignedGenerators { get; set; } = [];
    public List<NodeBoost> Boosts { get; set; }

    public GeneratorNode()
    {
        NodeType = NodeType.Generator;
    }
    
    public override void BuyNode()
    {
        base.BuyNode();
        
        Main.AddGenerator(new Generator()
        {
            Id = $"{Id}_{NodeLevel}",
            EnergyToAdd = BaseResourceToGenerate,
            Timeout = BaseTimeout,
            Resource = Resource,
            Boosts = Boosts,
            
            EnergyCost = EnergyCost
        });
        
        AssignedGenerators.Add($"{Id}_{NodeLevel}");
    }
}
