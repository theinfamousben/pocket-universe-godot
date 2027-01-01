using System;
using System.Collections.Generic;
using Godot;
using PocketUniverse.Types;
using Resource = PocketUniverse.Types.Resource;

namespace PocketUniverse.Scripts;

public class Generator
{
    public string Id;
    public double EnergyToAdd;
    public double Timeout;
    public double Timer;
    public Resource Resource;
    public List<NodeBoost> Boosts;

    public double EnergyCost;

    public Generator(float energyToAdd)
    {
        EnergyToAdd = energyToAdd;
    }

    public Generator() { }

    public void Init()
    {
        Timer = 0;
    }

    public void Generate()
    {
        if (Main.Energy < EnergyCost) return;
        
        Main.SubtractResource(Math.Max(0, EnergyCost), Resource.Energy);

        float b = 1;
        if (Boosts is not null)
        {
            foreach (NodeBoost boost in Boosts)
            {
                if (boost.Active)
                {
                    b *= 1 + boost.Scale;
                }
            }
        }
        
        Main.AddResource(EnergyToAdd * b, Resource);
        Timer = 0;
    }

    public void RefreshTimer(double delta)
    {
        Timer += delta;
        if (Timer >= Timeout) Generate();
    }
}
