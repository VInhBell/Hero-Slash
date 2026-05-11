using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Top Bar")]
    public Text goldText;
    public Text gemText;
    public Text stageText;

    [Header("Hero UI")]
    public Text heroHpText;
    public Image heroHpBarFill;

    private void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.stageManager != null)
        {
            GameManager.Instance.stageManager.OnStageChanged += UpdateStageText;
        }
    }

    public void UpdateGold(int amount)
    {
        if (goldText != null)
            goldText.text = amount.ToString();
    }

    public void UpdateGem(int amount)
    {
        if (gemText != null)
            gemText.text = amount.ToString();
    }

    public void UpdateStageText(int stage)
    {
        if (stageText != null)
            stageText.text = "Stage " + stage;
    }

    public void UpdateHeroHealth(float current, float max)
    {
        if (heroHpText != null)
            heroHpText.text = $"{current}/{max}";
            
        if (heroHpBarFill != null)
            heroHpBarFill.fillAmount = current / max;
    }
}
