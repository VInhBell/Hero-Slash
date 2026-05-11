using UnityEngine;

public class DamageSystem : MonoBehaviour
{
    public static DamageSystem Instance { get; private set; }

    [Header("Prefabs")]
    public GameObject normalDamageTextPrefab;
    public GameObject critDamageTextPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SpawnDamageText(Vector2 position, float damage, bool isCrit)
    {
        GameObject prefab = isCrit ? critDamageTextPrefab : normalDamageTextPrefab;
        if (prefab != null)
        {
            GameObject textObj = Instantiate(prefab, position, Quaternion.identity);
            
            // Assume the prefab has a TextMesh or TextMeshPro component
            // TextMeshPro textMesh = textObj.GetComponentInChildren<TextMeshPro>();
            // if (textMesh != null) textMesh.text = damage.ToString("F0");

            // Xóa text sau 1 giây
            Destroy(textObj, 1f);
        }
    }
}
