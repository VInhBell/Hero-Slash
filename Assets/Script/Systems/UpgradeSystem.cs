using UnityEngine;
using UnityEngine.UI;

public class UpgradeSystem : MonoBehaviour
{
    [Header("UI References")]
    public Text atkUpgradeCostText;
    public Text hpUpgradeCostText;

    [Header("Upgrade Values")]
    public float atkIncreasePerLevel = 2f;
    public float hpIncreasePerLevel = 10f;
    
    private int atkLevel = 1;
    private int hpLevel = 1;

    private int GetAtkUpgradeCost() => 10 * atkLevel;
    private int GetHpUpgradeCost() => 10 * hpLevel;

    private void Start()
    {
        UpdateUI();
    }

    public void UpgradeAttack()
    {
        int cost = GetAtkUpgradeCost();
        if (GameManager.Instance.SpendGold(cost))
        {
            atkLevel++;
            GameManager.Instance.heroController.baseAttack += atkIncreasePerLevel;
            UpdateUI();
            Debug.Log($"Upgraded Attack to {GameManager.Instance.heroController.baseAttack}");
        }
        else
        {
            Debug.Log("Not enough gold!");
        }
    }

    public void UpgradeHp()
    {
        int cost = GetHpUpgradeCost();
        if (GameManager.Instance.SpendGold(cost))
        {
            hpLevel++;
            GameManager.Instance.heroController.maxHp += hpIncreasePerLevel;
            GameManager.Instance.heroController.currentHp += hpIncreasePerLevel;
            GameManager.Instance.uiManager.UpdateHeroHealth(GameManager.Instance.heroController.currentHp, GameManager.Instance.heroController.maxHp);
            UpdateUI();
            Debug.Log($"Upgraded Max HP to {GameManager.Instance.heroController.maxHp}");
        }
        else
        {
            Debug.Log("Not enough gold!");
        }
    }

    private void UpdateUI()
    {
        if (atkUpgradeCostText != null)
            atkUpgradeCostText.text = $"Cost: {GetAtkUpgradeCost()} G";
            
        if (hpUpgradeCostText != null)
            hpUpgradeCostText.text = $"Cost: {GetHpUpgradeCost()} G";
    }
}
