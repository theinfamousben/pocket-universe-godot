using System;
using System.Collections.Generic;
using Godot;
using PocketUniverse.Types;
using Resource = PocketUniverse.Types.Resource;

namespace PocketUniverse.Scripts.Nodes;

public partial class Node : Control
{
    [Export] public string Id { get; set; }
    [Export] public string Title { get; set; }
    [Export] public bool NodeVisible { get; set; } = true;
    [Export] public bool Unlocked { get; set; } = true;
    [Export] public int NodeLevel { get; set; }
    [Export] public double BaseCost { get; set; }
    [Export] public double CostMultiplier { get; set; }
    public NodeType NodeType { get; set; }
    public List<Node> ParentNodes = [];
    
    // ----- NODES -----
    public Button Button { get; protected set; }
    public RichTextLabel NodeTitle { get; protected set; }
    public RichTextLabel NodeCost { get; protected set; }

    // ----- METHODS -----
    public virtual double CalculateCost() => BaseCost * Math.Pow(CostMultiplier, NodeLevel);
    public virtual void BuyNode()
    {
        if (Main.Energy < CalculateCost()) return;
        if (!Unlocked) return;
        
        Main.SubtractResource(CalculateCost(), Resource.Energy);
        NodeLevel++;
    }
    public virtual string FormatTitle() => $"{Title}";

    public override void _Ready()
    {
        Button = GetNode<Button>("VBoxContainer/Button");
        NodeTitle = GetNode<RichTextLabel>("VBoxContainer/NodeTitle");
        NodeCost = GetNode<RichTextLabel>("VBoxContainer/NodeCost");

        Button.Pressed += ClickAction;
    }

    public override void _Process(double delta)
    {
        // todo: fix
        if (Main.SelectedNode == Id)
        {
            Button.SetPressedNoSignal(true);
        }
        else
        {
            Button.SetKeepPressedOutside(false);
        }
        
        if (ParentNodes.Count > 0)
        {
            int numOfUnlocked = 0, numOfBought = 0;

            foreach (var node in ParentNodes)
            {
                if (node.NodeLevel >= 1) numOfBought++;
                if (node.Unlocked) numOfUnlocked++;
            }

            NodeVisible = numOfUnlocked == ParentNodes.Count;
            Unlocked = numOfBought == ParentNodes.Count;
        }

        NodeTitle.Text = FormatTitle();
        NodeCost.Text = Unlocked ? $"{CalculateCost()} Energy" : "Locked";
    }

    public virtual void ClickAction()
    {
        if (CameraController.WasDragging) return;
        GD.Print("Clicked");
        if (Main.SelectedNode != Id) Main.SetSelectedNode(Id);
        else BuyNode();
    }

    public virtual void DrawLinesToParents()
    {
        
    }
}
