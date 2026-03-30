using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TabManager : MonoBehaviour
{
    
    public List<TabButton> tabButtons;
    public TabButton selectedTab; 
    public List<GameObject> panelsToSwap;

    public void Subscribe(TabButton tabButton)
    {
        tabButtons ??= new List<TabButton>();                
        tabButtons.Add(tabButton);
    }

    public void OnTabEnter(TabButton button) //When starting to hover over a tab
    {
        if (selectedTab == null || button != selectedTab)
        {
            RectTransform rt = button.GetComponent<RectTransform>();
            rt.localScale = Vector3.one * 1.10f;
        }
    }

    public void OnTabExit(TabButton button) //When stopping to hover over a tab
    {
        if (button != selectedTab)
        {
            RectTransform rt = button.GetComponent<RectTransform>();
            rt.localScale = Vector3.one;
        }
    }

    public void OnTabSelected(TabButton button) //When clicking a tab
    {
        selectedTab = button;
        ResetTabs();

        RectTransform rt = button.GetComponent<RectTransform>();
        rt.localScale = Vector3.one * 1.10f;

        //Enables the one corresponding to the selected tab
        int index = button.transform.GetSiblingIndex();
        for (int i = 0; i < panelsToSwap.Count; i++)
        {            
            if (i == index)
            {
                panelsToSwap[i].SetActive(true);
            }
            else
            {
                panelsToSwap[i].SetActive(false);
            }
        }
    }
    
    public void ResetTabs()
    {
        foreach(TabButton button in tabButtons)
        {
            RectTransform rt = button.GetComponent<RectTransform>();
            rt.localScale = Vector3.one;
        }
    }
    
}
