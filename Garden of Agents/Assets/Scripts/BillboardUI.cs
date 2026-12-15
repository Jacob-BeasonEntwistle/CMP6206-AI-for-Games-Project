using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class BillboardUI : MonoBehaviour
{
    private IAIStatsProvider statsProvider;

    private Camera mainCamera;
    
    public TMP_Text nameText;
    public TMP_Text typeText;
    public TMP_Text currentActionText;
    public TMP_Text positionText;
    public TMP_Text targetText;

    public TMP_Text specialStatsText;

    public float debugTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;

        statsProvider = GetComponentInParent<IAIStatsProvider>();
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

    private void LateUpdate()
    {
        if (mainCamera == null) return;

        transform.rotation = Quaternion.LookRotation(
            transform.position - mainCamera.transform.position);
    }

    public void RefreshAIStats()
    {
        if (statsProvider == null) return;

        BasicAIStats basicStats = statsProvider.GetBasicAIStats();

        nameText.text = basicStats.Name;
        typeText.text = basicStats.Type;
        currentActionText.text = basicStats.Action;
        positionText.text = basicStats.Position;
        targetText.text = basicStats.Target;

        SpecialAIStat[] specialStats = statsProvider.GetSpecialAIStats();

        specialStatsText.text = "";

        foreach (SpecialAIStat stat in specialStats)
        {
            specialStatsText.text += $"{stat.Label}: {stat.Value}\n";
        }
    }
}
