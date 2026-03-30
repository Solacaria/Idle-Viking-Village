using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Linq;


public class GameManager : MonoBehaviour
{
   

    private List<UnitManager> unitManagers;
    public GoldManager goldManager;
    public UpgradeManager upgradeManager;
    public TabManager tabManager;
    public TMP_Text CurrentGoldText;
    public Button reset;
    public Button cheatButton;

    
    #region Units

    #region Digging

    public TMP_Text NumberDigText;
    public DigManager digManager; 
    public Button digButton;

    #endregion

    #region Farmers

    public FarmerManager farmerManager;
    public Button BuyFarmerButton;
    public TMP_Text FarmerValueText;
    public TMP_Text NumberFarmerText;


    #endregion

    #region Foragers

    public ForagerManager foragerManager;
    public Button BuyForagerButton;
    public TMP_Text ForagerValueText;
    public TMP_Text NumberForagerText;


    #endregion

    #region Woodcutters
    
    public WoodcutterManager woodcutterManager;
    public Button BuyWoodcutterButton;
    public TMP_Text WoodcutterValueText;
    public TMP_Text NumberWoodcutterText;


    #endregion

    #region Huskarls

    public HuskarlManager huskarlManager;
    public Button BuyHuskarlButton;
    public TMP_Text HuskarlValueText;
    public TMP_Text NumberHuskarlText;

    #endregion

    #endregion
    
    public void CheatGold()
    {
        goldManager.AddGold(10_000);
        UpdateUI();
    }


    private void Awake()
    { 
        unitManagers = FindObjectsByType<UnitManager>(FindObjectsSortMode.None).ToList();
    }

    public void Start()
    {
        StartCoroutine(GoldTick());
        StartCoroutine(UIUpdater());
        UpdateUI();
    }

    private IEnumerator UIUpdater() //Updates UI 20 times per second
    {
        while (true)
        {
            UpdateUI();
            yield return new WaitForSeconds(0.05f);
        }
    }
    private IEnumerator GoldTick() //Ticks in gold every second
    {
        while (true)
        {
            goldManager.GPSTracker(unitManagers);
            yield return new WaitForSeconds(1);
        }
    }

    private void UpdateUI()
    {
        if (tabManager?.selectedTab?.name == "UpgradesButton")
            upgradeManager.SetUpgradePriceCost();
            

        string gps = "";
        if (farmerManager.currentFarmers < 20) gps = $"{goldManager.goldPerSecond:F1}";
        if (goldManager.currentGold < 500_000_000 && farmerManager.currentFarmers > 20) gps = $"{goldManager.goldPerSecond:N0}";
        if (goldManager.currentGold > 500_000_000 && farmerManager.currentFarmers > 20) gps = $"{goldManager.goldPerSecond:0.##E0}";

        string currGold = "";
        if (goldManager.currentGold < 5_000_000_000 && goldManager.goldPerSecond < 1000) currGold = $"{goldManager.currentGold:F1}";
        if (goldManager.currentGold < 5_000_000_000 && goldManager.goldPerSecond > 1000) currGold = $"{goldManager.currentGold:N0}";
        if (goldManager.currentGold > 5_000_000_000) currGold = $"{goldManager.currentGold:0.##E0}";

        CurrentGoldText.text = $"Gold: {currGold} \nGPS: {gps}";
       

        UpdateUIDig();
        UpdateUIFarmer();
        UpdateUIForager();
        UpdateUIWoodcutter();
        UpdateUIHuskarl();
        CheckUpgradeRows();
    }
    
    public void Reset() //TODO make this soft-reset or make something else out of it ? TBD
        {
            goldManager.ResetGold();
            upgradeManager.ResetUpgrades();
            NumberDigText.text = $"Gold gain: {digManager.digValue}";

            foreach (var manager in unitManagers)
            {
                manager.ResetUnit();
            }
            
            UpdateUI();
        }

    #region Clicking Units
    public void Dig()
    {
        digManager.Dig(goldManager);
        UpdateUI();
    }

    public void BuyFarmer()
    {
        farmerManager.BuyFarmer(goldManager);
        UpdateUI();
    }

    public void BuyForager()
    {
        foragerManager.BuyForager(goldManager);
        UpdateUI();
    }

    public void BuyWoodcutter()
    {
        woodcutterManager.BuyWoodcutter(goldManager);
        UpdateUI();
    }

    public void BuyHuskarl()
    {
        huskarlManager.BuyHuskarl(goldManager);
        UpdateUI();
    }

   #endregion

    #region UI Elements

    private void CheckUpgradeRows()
    {
        foreach (var panel in upgradeManager.upgradePanels)
        {
            var name = panel.name;
            if (name == "DigUpagres" || name == "FarmerUpgrades") continue;

            switch (name)
            {
                case "ForagerUpgrades":
                    if (foragerManager.currentForagers == 0) 
                        panel.SetActive(false);
                    else panel.SetActive(true);
                    continue;

                case "WoodcutterUpgrades":
                    if (woodcutterManager.currentWoodcutters == 0) 
                        panel.SetActive(false);
                    else panel.SetActive(true);
                    continue;

                case "HuskarlUpgrades":
                    if (huskarlManager.currentHuskarls == 0) 
                        panel.SetActive(false);
                    else panel.SetActive(true);
                    continue;
            }
        }
    }
    private void UpdateUIDig()
    {
        NumberDigText.text = $"Gold Gain: {digManager.digValue}";
    }

    private void UpdateUIFarmer()
    {
        BuyFarmerButton.interactable = goldManager.currentGold >= farmerManager.farmerPrice;

        FarmerValueText.text = $"Farmer\nPrice: {farmerManager.farmerPrice:N0}g";
        NumberFarmerText.text = $"Farmers: {farmerManager.currentFarmers}\nGPS: {farmerManager.GetGPS():F1}";
    }

    private void UpdateUIForager()
    {
        BuyForagerButton.gameObject.SetActive(goldManager.maxGold >= 350);
        BuyForagerButton.interactable = goldManager.currentGold >= foragerManager.foragerPrice;

        ForagerValueText.text = $"Forager\nPrice: {foragerManager.foragerPrice:N0}g";
        NumberForagerText.text = $"Foragers: {foragerManager.currentForagers}\nGPS: {foragerManager.GetGPS():N0}";
    }

    private void UpdateUIWoodcutter()
    {
        BuyWoodcutterButton.gameObject.SetActive(goldManager.maxGold >= 15_000);
        BuyWoodcutterButton.interactable = goldManager.currentGold >= woodcutterManager.woodcutterPrice;

        WoodcutterValueText.text = $"Woodcutter\nPrice: {woodcutterManager.woodcutterPrice:N0}g";
        NumberWoodcutterText.text = $"Woodcutters: {woodcutterManager.currentWoodcutters}\nGPS: {woodcutterManager.GetGPS():N0}";
    }

    private void UpdateUIHuskarl()
    {
        BuyHuskarlButton.gameObject.SetActive(goldManager.maxGold >= 35_000);
        BuyHuskarlButton.interactable = goldManager.currentGold >= huskarlManager.huskarlPrice;

        HuskarlValueText.text = $"Huskarl\nPrice: {huskarlManager.huskarlPrice:N0}g";
        NumberHuskarlText.text = $"Huskarls: {huskarlManager.currentHuskarls}\nGPS: {huskarlManager.GetGPS():N0}";
    }

    #endregion

}
