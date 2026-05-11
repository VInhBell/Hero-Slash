using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public int currentGold;
    public int currentGem;

    [Header("References")]
    public HeroController heroController;
    public StageManager stageManager;
    public UIManager uiManager;
    public UpgradeSystem upgradeSystem;
    public MonsterSpawner monsterSpawner;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Load data initially if needed (can integrate with APIManager later)
        // For now, initialize UI
        uiManager.UpdateGold(currentGold);
        uiManager.UpdateGem(currentGem);
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        uiManager.UpdateGold(currentGold);
    }

    public bool SpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            uiManager.UpdateGold(currentGold);
            return true;
        }
        return false;
    }
}
