using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HuskarlManager : UnitManager
{
    public enum HuskarlUpgrade { Stone_Axe = 1, Iron_Axe, Steel_Axe, Titanium_Axe, Diamond_Axe }
    public int currentHuskarls { get; private set; } = 0;
    public double huskarlPrice = 50_000;
    public double baseHuskarlValue = 250;
    public float upgMultiplier = 2.5f;
    public double huskarlValue => CheckHuskarlUpgrades();
    public List<double> huskarlUpgradeCosts = new List<double>() //costs for each huskarl upgrade level
    {
        0, //Just a placeholder for index 0, so levels can start at 1
        150000,
        7500000,
        30_000000,
        100_000000,
        225_000000
    };
    public bool hasStoneAxe = false;
    public bool hasIronAxe = false;
    public bool hasSteelAxe = false;
    public bool hasTitaniumAxe = false;
    public bool hasDiamondAxe = false;
    public override double GetGPS() => currentHuskarls * huskarlValue;
 
    public void BuyHuskarl(GoldManager gm)
    {
        if (gm.currentGold < huskarlPrice) return;
        currentHuskarls++;
        gm.AddGold(-huskarlPrice);

        if (currentHuskarls <= 10)
            huskarlPrice = (int)Math.Round(huskarlPrice * 1.20);
        else huskarlPrice = (int)Math.Round(huskarlPrice * 1.10);
    }
    private double CheckHuskarlUpgrades()
    {
        double value = baseHuskarlValue;
        if (hasStoneAxe) value *= upgMultiplier;
        if (hasIronAxe) value *= upgMultiplier;
        if (hasSteelAxe) value *= upgMultiplier;
        if (hasTitaniumAxe) value *= upgMultiplier;
        if (hasDiamondAxe) value *= upgMultiplier;
        return value;
    }
    public void ApplyUpgrade(HuskarlUpgrade upgrade)
    {
        switch (upgrade)
        {
            case HuskarlUpgrade.Stone_Axe: 
                hasStoneAxe = true; 
                break;
            case HuskarlUpgrade.Iron_Axe: 
                hasIronAxe = true; 
                break;
            case HuskarlUpgrade.Steel_Axe: 
                hasSteelAxe = true; 
                break;
            case HuskarlUpgrade.Titanium_Axe: 
                hasTitaniumAxe = true; 
                break;
            case HuskarlUpgrade.Diamond_Axe: 
                hasDiamondAxe = true; 
                break;
        }
    }
    public override void ResetUnit()
    {
        currentHuskarls = 0;
        huskarlPrice = 500;
        hasStoneAxe = false;
        hasIronAxe = false;
        hasSteelAxe = false;
        hasTitaniumAxe = false;
        hasDiamondAxe = false;
        CheckHuskarlUpgrades();
    }


}
