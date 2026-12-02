using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class FixedUI : MonoBehaviour
{
    private IStorageStatsProvider statsProvider;

    public TMP_Text storageTypeText;
    public TMP_Text maxResourceOneText;
    public TMP_Text maxResourceTwoText;
    public TMP_Text resourceOneCountText;
    public TMP_Text resourceTwoCountText;

    public TMP_Text specialStatsText;

    public float debugTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        statsProvider = GetComponentInParent<IStorageStatsProvider>();
    }

    private void Update()
    {
        debugTimer += Time.deltaTime;

        if (debugTimer >= 0.25f)
        {
            debugTimer = 0;

            // Update Stats
            RefreshAIStats();
        }
    }

    public void RefreshAIStats()
    {
        if (statsProvider == null) return;

        BasicStorageStats basicStats = statsProvider.GetBasicStorageStats();

        storageTypeText.text = basicStats.StorageType;
        maxResourceOneText.text = basicStats.MaxNectar;
        maxResourceTwoText.text = basicStats.MaxPollen;
        resourceOneCountText.text = basicStats.Nectar;
        resourceTwoCountText.text = basicStats.Pollen;

        SpecialStorageStat[] specialStats = statsProvider.GetSpecialStorageStats();

        specialStatsText.text = "";

        foreach (SpecialStorageStat stat in specialStats)
        {
            specialStatsText.text += $"{stat.Label}: {stat.Value}\n";
        }
    }
}
