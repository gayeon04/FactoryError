
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FactoryMapController : MonoBehaviour
{
    [Header("Stages")]
    public FactorySectorUI[] sectors;

    [Header("Progress")]
    public TMP_Text progressText;
    public Slider progressSlider;

    [Header("Final Product")]
    public Button produceButton;
    public TMP_Text produceButtonText;

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        foreach (FactorySectorUI sector in sectors)
        {
            if (sector != null)
                sector.Refresh();
        }

        int count = FactoryProgress.GetClearedCount();

        progressText.text =
            $"FACTORY REPAIRED : {count} / 5";

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 1f;

        progressSlider.value =
            FactoryProgress.GetProgress();

        bool allRepaired =
            FactoryProgress.IsFactoryRepaired();

        bool productObtained =
            FactoryProgress.IsProductObtained();

        produceButton.interactable = allRepaired;

        if (productObtained)
        {
            produceButtonText.text =
                "VIEW FINAL PRODUCT";
        }
        else if (allRepaired)
        {
            produceButtonText.text =
                "PRODUCE FINAL PRODUCT";
        }
        else
        {
            produceButtonText.text =
                "REPAIR ALL SECTORS FIRST";
        }
    }

    public void ProduceFinalProduct()
    {
        if (!FactoryProgress.IsFactoryRepaired())
            return;

        SceneManager.LoadScene("Ending");
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
