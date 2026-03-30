using System;
using System.Collections.Generic;
using UnityEngine;

public class ForagerManager : UnitManager
{
    
    public enum ForagerUpgrade {Stone_Wheels = 1, Iron_Wheels, Steel_Wheels, Titanium_Wheels, Diamond_Wheels};
    public int currentForagers = 0;
    public double foragerPrice = 500;
    private double baseForagerValue = 10; 
    public float upgMultiplier = 2.5f;   
    public double foragerValue => CheckForagerUpgrades();
    public List<double> foragerUpgradeCosts = new List<double>(){
        0, //Just a placeholder for index 0, so levels can start at 1
        3_750,
        28_125,
        210_937,
        1_582_031,
        11_865_234

    };
    public bool hasStoneWheels = false;
    public bool hasIronWheels = false;
    public bool hasSteelWheels = false;
    public bool hasTitaniumWheels = false;
    public bool hasDiamondWheels = false;
    public override double GetGPS() => currentForagers * foragerValue;
    public void BuyForager(GoldManager gm)
    {
        if (gm.currentGold < foragerPrice) return;
        currentForagers++;
        gm.AddGold(-foragerPrice);
        
        if (currentForagers <= 10)
            foragerPrice = (int)Math.Round(foragerPrice * 1.20);
        else foragerPrice = (int)Math.Round(foragerPrice * 1.10);
    }

    public double CheckForagerUpgrades()
    {
        double value = baseForagerValue;
        if (hasStoneWheels) value *= upgMultiplier;
        if (hasIronWheels) value *= upgMultiplier;
        if (hasSteelWheels) value *= upgMultiplier;
        if (hasTitaniumWheels) value *= upgMultiplier;
        if (hasDiamondWheels) value *= upgMultiplier;
        return value;
    }

    public void ApplyUpgrade(ForagerUpgrade upgrade)
    {
        switch (upgrade)
        {
            case ForagerUpgrade.Stone_Wheels:
                hasStoneWheels = true;
                break;

            case ForagerUpgrade.Iron_Wheels:
                hasIronWheels = true;
                break;

            case ForagerUpgrade.Steel_Wheels:
                hasSteelWheels = true;
                break;

            case ForagerUpgrade.Titanium_Wheels:
                hasTitaniumWheels = true;
                break;

            case ForagerUpgrade.Diamond_Wheels:
                hasDiamondWheels = true;
                break;
        }
    }

    public override void ResetUnit()
    {
        currentForagers = 0;
        foragerPrice = 500;
        hasStoneWheels = false;
        hasIronWheels = false;
        hasSteelWheels = false;
        hasTitaniumWheels = false;
        hasDiamondWheels = false;
        CheckForagerUpgrades();
    }















}
