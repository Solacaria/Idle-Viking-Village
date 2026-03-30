using System.Collections.Generic;
using UnityEngine;

public class DigManager :  MonoBehaviour
{
    public enum DigUpgrade { Stone_Shovel = 1, Iron_Shovel, Steel_Shovel, Titanium_Shovel, Diamond_Shovel }
    public bool hasStoneShovel = false;
    public bool hasIronShovel = false;
    public bool hasSteelShovel = false;
    public bool hasTitaniumShovel = false;
    public bool hasDiamondShovel = false;
    public double baseDigValue = 1;
    public float upgMultiplier = 2;
    public double digValue => CheckDigUpgrades();
    public List<double> digUpgradeCosts = new List<double>() //costs for each dig upgrade level
    {
        0, //Just a placeholder for index 0, so levels can start at 1
        100,
        750,
        5_625,
        42_187,
        316_406
    };
    
    public void Dig(GoldManager gm)
    {
        gm.AddGold(digValue);
    }

    private double CheckDigUpgrades()
    {
        double value = baseDigValue;
        if (hasStoneShovel) value *= upgMultiplier;
        if (hasIronShovel) value *= upgMultiplier;
        if (hasSteelShovel) value *= upgMultiplier;
        if (hasTitaniumShovel) value *= upgMultiplier;
        if (hasDiamondShovel) value *= upgMultiplier;
        return value;
    }

    public void ApplyUpgrade(DigUpgrade upgrade)
    {
        switch (upgrade)
        {
            case DigUpgrade.Stone_Shovel: 
                hasStoneShovel = true; 
                break;

            case DigUpgrade.Iron_Shovel: 
                hasIronShovel = true; 
                break;

            case DigUpgrade.Steel_Shovel: 
                hasSteelShovel = true; 
                break;

            case DigUpgrade.Titanium_Shovel: 
                hasTitaniumShovel = true; 
                break;

            case DigUpgrade.Diamond_Shovel: 
                hasDiamondShovel = true; 
                break;
        }
    }

    public void ResetDig()
    {
        hasStoneShovel = false;
        hasIronShovel = false;
        hasSteelShovel = false;
        hasTitaniumShovel = false;
        hasDiamondShovel = false;
        CheckDigUpgrades();
    }
}
