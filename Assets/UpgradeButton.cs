using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

[RequireComponent(typeof(Image))]
public class UpgradeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public UpgradeManager upgradeManager;
    public Image background;
    

    public void OnPointerClick(PointerEventData eventData)
    {
        upgradeManager.OnUpgradeSelected(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        upgradeManager.OnUpgradedEnter(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        upgradeManager.OnUpgradeExit(this);
    }

    void Start()
    {
        background = GetComponent<Image>();
        upgradeManager.Subscribe(this);
    }

    void Update()
    {
        
    }
}
