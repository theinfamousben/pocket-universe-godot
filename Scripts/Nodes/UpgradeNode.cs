using Godot;
using PocketUniverse.Data;
using PocketUniverse.Types;

namespace PocketUniverse.Scripts.Nodes;

public partial class UpgradeNode : Node
{
    [Export] public string RelatedNodeId;
    public NodeBoost RelatedBoost;

    public UpgradeNode()
    {
        NodeType = NodeType.Upgrade;
    }
    
    public override void BuyNode()
    {
        if (NodeLevel >= 1) return; // Is it already unlocked?
        base.BuyNode();

        foreach (Generator generator in Main.Generators)
        {
            if (generator.Id.StartsWith(RelatedNodeId))
            {
                RelatedBoost.Active = true;
            }
        }
    }

    public override void _Ready()
    {
        base._Ready();

        RelatedBoost = NodeBoosts.Test;
    }
}
