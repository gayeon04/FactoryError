
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FactorySectorUI : MonoBehaviour
{
    [Header("Stage")]
    public StageData stageData;
    public string sceneName;

    [Header("UI")]
    public Button button;
    public TMP_Text nameText;
    public TMP_Text statusText;

    private void Awake()
    {
        button.onClick.AddListener(EnterStage);
    }

    public void Refresh()
    {
        if (stageData == null)
            return;

        int id = stageData.stageID;

        bool cleared =
            FactoryProgress.IsCleared(id);

        nameText.text =
            $"Stage {id:00} - {stageData.stageName}";

        statusText.text = cleared
            ? $"REPAIRED | Best : {FactoryProgress.GetBestScore(id)}"
            : "SYSTEM ERROR";

        statusText.color = cleared
            ? Color.green
            : Color.red;
    }

    public void EnterStage()
    {
        if (stageData == null)
            return;

        if (string.IsNullOrEmpty(sceneName))
            return;

        SceneManager.LoadScene(sceneName);
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(EnterStage);
        }
    }
}
