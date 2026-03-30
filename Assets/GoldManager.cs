using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GoldManager : MonoBehaviour
{
    
    public double currentGold = 0;
    public double goldPerSecond = 0;
    public double maxGold = 0;    


    public void AddGold(double amount)
    {
        currentGold += amount;
        if (currentGold > maxGold)
            maxGold = currentGold;
    }

    public void SetGPS(double gps){
        goldPerSecond = gps;
    }
    public void ResetGold()
    {
        currentGold = 0;
        goldPerSecond = 0;
        maxGold = 0;
    }


    public void GPSTracker(List<UnitManager> unitManagers)
    {
        double totalGPS = 0;
        foreach (var manager in unitManagers)
        {
            totalGPS += manager.GetGPS();
        }

        SetGPS(totalGPS);
        AddGold(goldPerSecond);
    }
}
