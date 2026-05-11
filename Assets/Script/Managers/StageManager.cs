using UnityEngine;
using System;

public class StageManager : MonoBehaviour
{
    public int currentStage = 1;
    public int monstersKilledInStage = 0;
    public int monstersToNextStage = 10;
    
    public event Action<int> OnStageChanged;

    private void Start()
    {
        OnStageChanged?.Invoke(currentStage);
    }

    public void OnMonsterKilled()
    {
        monstersKilledInStage++;
        if (monstersKilledInStage >= monstersToNextStage)
        {
            AdvanceStage();
        }
    }

    private void AdvanceStage()
    {
        currentStage++;
        monstersKilledInStage = 0;
        
        // Cứ mỗi 10 stage có thể là Boss Stage
        if (currentStage % 10 == 0)
        {
            Debug.Log("Boss Stage!");
            // Kích hoạt logic spawn boss ở MonsterSpawner
        }

        OnStageChanged?.Invoke(currentStage);
    }
}
