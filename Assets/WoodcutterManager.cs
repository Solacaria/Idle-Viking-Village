using System;
using System.Collections.Generic;
using UnityEngine;

public class WoodcutterManager : UnitManager
{
    public enum WoodcutterUpgrade { Stone_Lumberaxe = 1, Iron_Lumberaxe, Steel_Lumberaxe, Titanium_Lumberaxe, Diamond_Lumberaxe }
    public int currentWoodcutters = 0;
    public double woodcutterPrice = 17_500;
    public double baseWoodcutterValue = 50;
    public float upgMultiplier = 2.5f;
    public double woodcutterValue => CheckWoodcutterUpgrades();
    public List<double> woodcutterUpgradeCosts = new List<double>()
    {
        0, //Just a placeholder for index 0, so levels can start at 1
        131_250,
        984_375,
        7_382_812,
        55_371_093,
        415_283_203
    };
    public bool hasStoneAxe = false;
    public bool hasIronAxe = false;
    public bool hasSteelAxe = false;
    public bool hasTitaniumAxe = false;
    public bool hasDiamondAxe = false;

    public override double GetGPS() => currentWoodcutters * woodcutterValue;

    public void BuyWoodcutter(GoldManager gm)
    {
        if (gm.currentGold < woodcutterPrice) return;
        currentWoodcutters++;
        gm.AddGold(-woodcutterPrice);

        if (currentWoodcutters <= 10)
            woodcutterPrice = (int)Math.Round(woodcutterPrice * 1.20);
        else woodcutterPrice = (int)Math.Round(woodcutterPrice * 1.10);
    }

    private double CheckWoodcutterUpgrades()
    {
       double value = baseWoodcutterValue;
        if (hasStoneAxe) value *= upgMultiplier;
        if (hasIronAxe) value *= upgMultiplier;
        if (hasSteelAxe) value *= upgMultiplier;
        if (hasTitaniumAxe) value *= upgMultiplier;
        if (hasDiamondAxe) value *= upgMultiplier;
        return value;
    }

    public void ApplyUpgrade(WoodcutterUpgrade upgrade)
    {
        switch (upgrade)
        {
            case WoodcutterUpgrade.Stone_Lumberaxe:
                hasStoneAxe = true;
                break;

            case WoodcutterUpgrade.Iron_Lumberaxe:
                hasIronAxe = true;
                break;

            case WoodcutterUpgrade.Steel_Lumberaxe:
                hasSteelAxe = true;
                break;

            case WoodcutterUpgrade.Titanium_Lumberaxe:
                hasTitaniumAxe = true;
                break;

            case WoodcutterUpgrade.Diamond_Lumberaxe:
                hasDiamondAxe = true;
                break;
        }
    }

    public override void ResetUnit()
    {
        woodcutterPrice = 17_500;
        currentWoodcutters = 0;
        hasStoneAxe = false;
        hasIronAxe = false;
        hasSteelAxe = false;
        hasTitaniumAxe = false;
        hasDiamondAxe = false;
        CheckWoodcutterUpgrades();
    }
}
