using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    public List<UpgradeButton> upgradeButtons;
    public List<GameObject> upgradePanels;
    private readonly Dictionary<string, int> numberConverter = new Dictionary<string, int>()
        {
            { "One", 1 },
            { "Two", 2 },
            { "Three", 3 },
            { "Four", 4 },
            { "Five", 5 },
            { "Six", 6 },
            { "Seven", 7 },
        };
    public DigManager digManager;
    public FarmerManager farmerManager;
    public ForagerManager foragerManager;
    public WoodcutterManager woodcutterManager;
     public HuskarlManager huskarlManager;
    public GameManager gameManager;
    public GoldManager goldManager;

    #region Unit text boxes

    public List<TMP_Text> upgradeTexts;
    public TMP_Text DigUpgradeText;
    public TMP_Text DigUpgradeCostText;
    public TMP_Text FarmerUpgradeText;
    public TMP_Text FarmerUpgradeValueText;
    public TMP_Text ForagerUpgradeText;
    public TMP_Text ForagerUpgradeValueText;
    public TMP_Text WoodcutterUpgradeText;
    public TMP_Text WoodcutterUpgradeValueText;
    public TMP_Text HuskarlUpgradeText;
    public TMP_Text HuskarlUpgradeValueText;

    #endregion

    private IReadOnlyList<double> digUpgradeCosts => digManager.digUpgradeCosts;
    private IReadOnlyList<double> farmerUpgradeCosts => farmerManager.farmerUpgradeCosts;
    private IReadOnlyList<double> huskarlUpgradeCosts => huskarlManager.huskarlUpgradeCosts;
    private IReadOnlyList<double> foragerUpgradeCosts => foragerManager.foragerUpgradeCosts;
    private IReadOnlyList<double> woodcutterUpgradeCosts => woodcutterManager.woodcutterUpgradeCosts;
    
    
    private void Awake() //Fills list with desired text elements on loadup
    {
        upgradeTexts = new()
        {
            DigUpgradeText,
            DigUpgradeCostText,
            FarmerUpgradeText,
            FarmerUpgradeValueText,
            ForagerUpgradeText,
            ForagerUpgradeValueText,
            WoodcutterUpgradeText,
            WoodcutterUpgradeValueText,
            HuskarlUpgradeText,
            HuskarlUpgradeValueText,
        };
    }
    public void ResetUpgrades()
    {
        foreach (UpgradeButton button in upgradeButtons)
        {
            Button upgBtn = button.GetComponent<Button>();
            RectTransform rt = button.GetComponent<RectTransform>();
            upgBtn.interactable = false;
            GameObject checkmark = button.transform.Find("Checkmark").gameObject;
            rt.localScale = Vector3.one;
            checkmark.SetActive(false);
        }
    }

    public void Subscribe(UpgradeButton button)
    {
        upgradeButtons ??= new List<UpgradeButton>();
        upgradeButtons.Add(button);
    }

    public void OnUpgradedEnter(UpgradeButton button) //When hovering over an upgrade
    {
        (string type, int level) = GetUpgradeTypeAndLevel(button);
        ResetTextboxes();


        switch (type)
        {
            case "Dig":
                var digUpgrade = (DigManager.DigUpgrade)level;
                var (dig_Material, dig_Tool) = GetUpgradePrefixAndSuffix(digUpgrade.ToString());
                DigUpgradeCostText.text = $"Cost: {digUpgradeCosts[level]:N} gold";
                DigUpgradeText.text = $"Upgrades dig to {dig_Material} {dig_Tool}, increasing gold per click to {digManager.digValue * digManager.upgMultiplier}.";
                break;
            case "Farmer":
                var farmerUpgrade = (FarmerManager.FarmerUpgrade)level;
                var (farmer_Material, farmer_Tool)  = GetUpgradePrefixAndSuffix(farmerUpgrade.ToString());
                FarmerUpgradeValueText.text = $"Cost: {farmerUpgradeCosts[level]:N} gold";
                FarmerUpgradeText.text = $"Upgrades farmer to {farmer_Material} {farmer_Tool}, increasing GPS to {farmerManager.farmerValue * farmerManager.upgMultiplier:N}.";
                break;
            case "Forager":
                var foragerUpgrade = (ForagerManager.ForagerUpgrade)level;
                var (forager_Material, forager_Tool) = GetUpgradePrefixAndSuffix(foragerUpgrade.ToString());
                ForagerUpgradeValueText.text = $"Cost: {foragerUpgradeCosts[level]:N} gold";
                ForagerUpgradeText.text = $"Upgrades forager to {forager_Material} {forager_Tool}, increasing GPS to {foragerManager.foragerValue * foragerManager.upgMultiplier:N}";
                break;
            case "Woodcutter":
                var woodcutterUpgrade = (WoodcutterManager.WoodcutterUpgrade)level;
                var (woodcutter_Material, woodcutter_Tool) = GetUpgradePrefixAndSuffix(woodcutterUpgrade.ToString());
                WoodcutterUpgradeValueText.text = $"Cost: {woodcutterUpgradeCosts[level]:N} gold";
                WoodcutterUpgradeText.text = $"Upgrades woodcutter to {woodcutter_Material} {woodcutter_Tool}, increasing GPS to {woodcutterManager.woodcutterValue * woodcutterManager.upgMultiplier:N}";
                break;
            case "Huskarl":
                var huskarlUpgrade = (HuskarlManager.HuskarlUpgrade)level;
                var (huskarl_Material, huskarl_Tool)  = GetUpgradePrefixAndSuffix(huskarlUpgrade.ToString());
                HuskarlUpgradeValueText.text = $"Cost: {huskarlUpgradeCosts[level]:N} gold";
                HuskarlUpgradeText.text = $"Upgrades huskarl to {huskarl_Material} {huskarl_Tool}, increasing GPS to {huskarlManager.huskarlValue * huskarlManager.upgMultiplier:N}.";
                break;
        }
    }

    public void OnUpgradeExit(UpgradeButton button) //When stopping to hover over an upgrade
    {
        ResetTextboxes();
    }
    
    public void OnUpgradeSelected(UpgradeButton button) //When clicking an upgrade
    {
        (string type, int level) = GetUpgradeTypeAndLevel(button);
        if (level == -1) return;

        var gold = goldManager.currentGold;

        switch (type)
        {
            case "Dig":
                if (gold < digUpgradeCosts[level]) return; 
                digManager.ApplyUpgrade((DigManager.DigUpgrade)level);
                goldManager.currentGold -= digUpgradeCosts[level];
                EnableCheckmarkOnButton(button);
                break;

            case "Farmer":
                if (gold < farmerUpgradeCosts[level]) return;
                farmerManager.ApplyUpgrade((FarmerManager.FarmerUpgrade)level);
                goldManager.currentGold -= farmerUpgradeCosts[level];
                EnableCheckmarkOnButton(button);
                break;
                
            case "Forager":
                if (gold < foragerUpgradeCosts[level]) return;
                foragerManager.ApplyUpgrade((ForagerManager.ForagerUpgrade)level);
                goldManager.currentGold -= foragerUpgradeCosts[level];
                EnableCheckmarkOnButton(button);
                break;

            case "Woodcutter":
                if (gold < woodcutterUpgradeCosts[level]) return;
                woodcutterManager.ApplyUpgrade((WoodcutterManager.WoodcutterUpgrade)level);
                goldManager.currentGold -= woodcutterUpgradeCosts[level];
                EnableCheckmarkOnButton(button);
                break;
                
            case "Huskarl":
                if (gold < huskarlUpgradeCosts[level]) return;
                huskarlManager.ApplyUpgrade((HuskarlManager.HuskarlUpgrade)level);
                goldManager.currentGold -= huskarlUpgradeCosts[level];
                EnableCheckmarkOnButton(button);
                break;
        }

    }

    private (string, int) GetUpgradeTypeAndLevel(UpgradeButton button) //Extracts type and level from button name
    {
        var type = GetUpgradeLevelPrefix(button);
        var level = GetUpgradeLevelIndex(button);
        return (type, level);
    }

    private (string, string) GetUpgradePrefixAndSuffix(string upgrade) //Extracts material prefix from upgrade enum string
    {        
        var stringArray = upgrade.Split("_");
        return (stringArray[0], stringArray[1]);
    }

    private int GetUpgradeLevelIndex(UpgradeButton button) //Gets the number from button name, converts string > int
    {
        foreach (var kvp in numberConverter)
        {
            if (button.name.Contains(kvp.Key))
                return kvp.Value;
        }
        return -1;
    }

    private string GetUpgradeLevelPrefix(UpgradeButton button) //Gets the type of upgrade button in text. "FarmerUpgradeButton" becomes "Farmer"
    {
        var splits = button.name.Split("Upgrade"); 
        return splits[0];
    }

    private void EnableCheckmarkOnButton(UpgradeButton button) //Adds a checkmark to an upgraded button and makes it non-interactable
    {
        Button upgBtn = button.GetComponent<Button>();
        RectTransform rt = button.GetComponent<RectTransform>();
        upgBtn.interactable = false;
        GameObject checkmark = button.transform.Find("Checkmark").gameObject;
        rt.localScale = Vector3.one;
        checkmark.SetActive(true);
    }

    private void ResetTextboxes() //Clears all upgrade description textboxes
    {
        foreach(var t in upgradeTexts)
        {
            t.text = "";
        }
    }

    #region Upgrade Button Interactable Setters
    private void EnableUpgradeButton(Button button, RectTransform rt, bool enable) //Controls whether an upgrade button is interactable
    {
        if (enable){
            button.interactable = true;
            rt.localScale = Vector3.one * 1.20f;
        }
        else {
            button.interactable = false;
            rt.localScale = Vector3.one;
        }
    }
    public void SetUpgradePriceCost() //Sets whether upgrade buttons are interactable based on current gold and current upgrades
    {
        foreach (UpgradeButton button in upgradeButtons)
        {
            (string type, int level) = GetUpgradeTypeAndLevel(button);
            Button upgBtn = button.GetComponent<Button>();
            
            switch (type)
            {
                case "Dig":
                    AdjustDigUpgradeButtons(upgBtn, level);
                    break;
            
                case "Farmer":
                    AdjustFarmerUpgradeButtons(upgBtn, level);
                    break;

                case "Forager":
                    AdjustForagerUpgradeButtons(upgBtn, level);
                    break;

                case "Woodcutter":
                    AdjustWoodcutterUpgradeButtons(upgBtn, level);
                    break;

                case "Huskarl":
                    AdjustHuskarlUpgradeButtons(upgBtn, level);
                    break;
            }
        }
    }
    private void AdjustDigUpgradeButtons(Button button, int level)
    {
        var gold = goldManager.currentGold;
        RectTransform rt = button.GetComponent<RectTransform>();
        bool canEnable;
        
        switch (level)
        {
            case 1:
                {
                    canEnable = !digManager.hasStoneShovel && gold >= digUpgradeCosts[1];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
            case 2:
                {
                    canEnable = !digManager.hasIronShovel && gold >= digUpgradeCosts[2];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
            case 3:
                {
                    canEnable = !digManager.hasSteelShovel && gold >= digUpgradeCosts[3];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
            case 4:
                {
                    canEnable = !digManager.hasTitaniumShovel && gold >= digUpgradeCosts[4];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
            case 5:
                {
                    canEnable = !digManager.hasDiamondShovel && gold >= digUpgradeCosts[5];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
        }

    }
    private void AdjustFarmerUpgradeButtons(Button button, int level)
    {
        var gold = goldManager.currentGold;
        RectTransform rt = button.GetComponent<RectTransform>();
        bool canEnable;

        switch (level)
        {
            case 1:
                {
                    canEnable = !farmerManager.hasStoneTool && gold >= farmerUpgradeCosts[1];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
            case 2:
                {
                    canEnable = !farmerManager.hasIronTool && gold >= farmerUpgradeCosts[2];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
            case 3:
                {
                    canEnable = !farmerManager.hasSteelTool && gold >= farmerUpgradeCosts[3];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
            case 4:
                {
                    canEnable = !farmerManager.hasTitaniumTool && gold >= farmerUpgradeCosts[4];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
            case 5:
                {
                    canEnable = !farmerManager.hasDiamondTool && gold >= farmerUpgradeCosts[5];
                    EnableUpgradeButton(button, rt, canEnable);
                    break;
                }
        }
    }
    private void AdjustForagerUpgradeButtons(Button button, int level)
    {
        var gold = goldManager.currentGold;
        RectTransform rt = button.GetComponent<RectTransform>();
        bool canEnable;

        switch (level)
        {
            case 1:
                canEnable = !foragerManager.hasStoneWheels  && gold >= foragerUpgradeCosts[1];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 2:
                canEnable = !foragerManager.hasIronWheels  && gold >= foragerUpgradeCosts[2];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 3:
                canEnable = !foragerManager.hasSteelWheels  && gold >= foragerUpgradeCosts[3];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 4:
                canEnable = !foragerManager.hasTitaniumWheels  && gold >= foragerUpgradeCosts[4];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 5:
                canEnable = !foragerManager.hasDiamondWheels  && gold >= foragerUpgradeCosts[5];
                EnableUpgradeButton(button, rt, canEnable);
                break;
        }

    }
    private void AdjustWoodcutterUpgradeButtons(Button button, int level)
    {
        var gold = goldManager.currentGold;
        RectTransform rt = button.GetComponent<RectTransform>();
        bool canEnable;

        switch (level)
        {
            case 1:
                canEnable = !woodcutterManager.hasStoneAxe  && gold >= woodcutterUpgradeCosts[1];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 2:
                canEnable = !woodcutterManager.hasIronAxe  && gold >= woodcutterUpgradeCosts[2];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 3:
                canEnable = !woodcutterManager.hasSteelAxe  && gold >= woodcutterUpgradeCosts[3];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 4:
                canEnable = !woodcutterManager.hasTitaniumAxe  && gold >= woodcutterUpgradeCosts[4];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 5:
                canEnable = !woodcutterManager.hasDiamondAxe  && gold >= woodcutterUpgradeCosts[5];
                EnableUpgradeButton(button, rt, canEnable);
                break;
        }

    }
    
    private void AdjustHuskarlUpgradeButtons(Button button, int level)
    {
        var gold = goldManager.currentGold;
        RectTransform rt = button.GetComponent<RectTransform>();
        bool canEnable;

        switch (level)
        {
            case 1:
                canEnable = !huskarlManager.hasStoneAxe  && gold >= huskarlUpgradeCosts[1];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 2:
                canEnable = !huskarlManager.hasIronAxe  && gold >= huskarlUpgradeCosts[2];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 3:
                canEnable = !huskarlManager.hasSteelAxe  && gold >= huskarlUpgradeCosts[3];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 4:
                canEnable = !huskarlManager.hasTitaniumAxe  && gold >= huskarlUpgradeCosts[4];
                EnableUpgradeButton(button, rt, canEnable);
                break;
            case 5:
                canEnable = !huskarlManager.hasDiamondAxe  && gold >= huskarlUpgradeCosts[5];
                EnableUpgradeButton(button, rt, canEnable);
                break;
        }
        
    }

    #endregion

}
    
