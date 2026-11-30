
using TMPro;
using UnityEngine;

public class StageGuideUI : MonoBehaviour
{
    [Header("Stage Data")]
    public StageData stageData;

    [Header("UI")]
    public GameObject guidePanel;

    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public TMP_Text objectiveText;
    public TMP_Text hintText;

    [Header("Settings")]
    public bool showOnStart = true;

    private void Start()
    {
        if (showOnStart)
            OpenGuide();
        else
            CloseGuide();
    }

    public void OpenGuide()
    {
        if (stageData == null)
            return;

        titleText.text =
            $"SECTOR {stageData.stageID:00}\n" +
            stageData.stageName;

        descriptionText.text =
            stageData.description;

        objectiveText.text =
            $"Required Products : " +
            $"{stageData.requiredProducts}\n" +

            $"Time Limit : " +
            $"{stageData.runDuration:0}s\n" +

            $"Budget : " +
            $"{stageData.initialBudget} G";

        hintText.text =
            stageData.hint;

        guidePanel.SetActive(true);
    }

    public void CloseGuide()
    {
        guidePanel.SetActive(false);
    }
}
