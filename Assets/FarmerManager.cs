using System;
using System.Collections.Generic;
using UnityEngine;

public class FarmerManager : UnitManager
{
    public enum FarmerUpgrade { Stone_Tool = 1, Iron_Tool, Steel_Tool, Titanium_Tool, Diamond_Tool }
    public int currentFarmers { get; private set; } = 0;
    public double farmerPrice = 10;
    private double baseFarmerValue = 1;
    public float upgMultiplier = 2.5f;
    public double farmerValue => CheckFarmerUpgrades();
    public List<double> farmerUpgradeCosts = new List<double>() //costs for each farmer upgrade level
    {
        0, //Just a placeholder for index 0, so levels can start at 1
        1_000,
        7_500,
        56_250,
        421_875,
        3_164_062
    };

    public bool hasStoneTool = false;
    public bool hasIronTool = false;
    public bool hasSteelTool = false;
    public bool hasTitaniumTool = false;
    public bool hasDiamondTool = false;
    public override double GetGPS() => currentFarmers * farmerValue;

    public void BuyFarmer(GoldManager gm)
    {
        if (gm.currentGold < farmerPrice) return;
        currentFarmers++;
        gm.AddGold(-farmerPrice);

        if (currentFarmers <= 10)
            farmerPrice = (int)Math.Round(farmerPrice * 1.20);
        else farmerPrice = (int)Math.Round(farmerPrice * 1.10);

    }

    private double CheckFarmerUpgrades()
    {
        double value = baseFarmerValue;
        if (hasStoneTool) value *= upgMultiplier;
        if (hasIronTool) value *= upgMultiplier;
        if (hasSteelTool) value *= upgMultiplier;
        if (hasTitaniumTool) value *= upgMultiplier;
        if (hasDiamondTool) value *= upgMultiplier;
        return value;
    }

    public void ApplyUpgrade(FarmerUpgrade upgrade)
    {
        switch (upgrade)
        {
            case FarmerUpgrade.Stone_Tool: 
                hasStoneTool = true; 
                break;
                
            case FarmerUpgrade.Iron_Tool:  
                hasIronTool = true; 
                break; 
           
            case FarmerUpgrade.Steel_Tool:
                hasSteelTool = true;
                break;
                  
            case FarmerUpgrade.Titanium_Tool:
                hasTitaniumTool = true;
                break;
             
            case FarmerUpgrade.Diamond_Tool:
                hasDiamondTool = true;
                break; 
        }
    }

    public override void ResetUnit()
    {
        currentFarmers = 0;
        farmerPrice = 10;
        hasStoneTool = false;
        hasIronTool = false;
        hasSteelTool = false;
        hasTitaniumTool = false;
        hasDiamondTool = false;
        CheckFarmerUpgrades();
    }

}
