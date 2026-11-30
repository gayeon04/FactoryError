
using TMPro;
using UnityEngine;

public enum TutorialStep
{
    SelectDevice,
    PlaceDevice,
    SelectPlacedDevice,
    StartProduction,
    CheckResult,
    Completed
}

public class TutorialManager : MonoBehaviour
{
    [Header("References")]
    public BuildManager buildManager;

    [Header("UI")]
    public GameObject tutorialPanel;
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public TMP_Text progressText;

    [Header("Settings")]
    public bool alwaysShowTutorial = false;

    public TutorialStep CurrentStep
    {
        get;
        private set;
    }

    private bool tutorialActive;

    private void Start()
    {
        tutorialPanel.SetActive(false);

        if (!alwaysShowTutorial &&
            FactoryProgress.IsTutorialCompleted())
        {
            return;
        }

        StartTutorial();
    }

    public void StartTutorial()
    {
        if (tutorialActive)
            return;

        tutorialActive = true;

        SubscribeEvents();

        SetStep(TutorialStep.SelectDevice);
    }

    private void SubscribeEvents()
    {
        buildManager.OnToolSelected +=
            HandleToolSelected;

        buildManager.OnDevicePlaced +=
            HandleDevicePlaced;

        buildManager.OnDeviceSelected +=
            HandleDeviceSelected;
    }

    private void UnsubscribeEvents()
    {
        if (buildManager == null)
            return;

        buildManager.OnToolSelected -=
            HandleToolSelected;

        buildManager.OnDevicePlaced -=
            HandleDevicePlaced;

        buildManager.OnDeviceSelected -=
            HandleDeviceSelected;
    }

    private void HandleToolSelected(
        DeviceData data)
    {
        if (!tutorialActive || data == null)
            return;

        if (CurrentStep ==
            TutorialStep.SelectDevice)
        {
            SetStep(
                TutorialStep.PlaceDevice);
        }
    }

    private void HandleDevicePlaced(
        PlacedDevice device)
    {
        if (!tutorialActive || device == null)
            return;

        if (CurrentStep ==
            TutorialStep.PlaceDevice)
        {
            SetStep(
                TutorialStep.SelectPlacedDevice);
        }
    }

    private void HandleDeviceSelected(
        PlacedDevice device)
    {
        if (!tutorialActive || device == null)
            return;

        if (CurrentStep ==
            TutorialStep.SelectPlacedDevice)
        {
            SetStep(
                TutorialStep.StartProduction);
        }
    }

    // FactoryGameManager에서 호출
    public void NotifyRunStarted()
    {
        if (!tutorialActive)
            return;

        SetStep(TutorialStep.CheckResult);

        // 가동 중에는 화면을 가리지 않도록 숨김
        tutorialPanel.SetActive(false);
    }

    // FactoryGameManager에서 호출
    public void NotifyResultShown()
    {
        if (!tutorialActive)
            return;

        CompleteTutorial();
    }

    private void SetStep(TutorialStep step)
    {
        CurrentStep = step;

        tutorialPanel.SetActive(true);

        progressText.text =
            $"{(int)step + 1} / 5";

        switch (step)
        {
            case TutorialStep.SelectDevice:

                titleText.text =
                    "SELECT DEVICE";

                descriptionText.text =
                    "Select a device from the toolbar.\n" +
                    "Shortcut: 1 - 5";

                break;

            case TutorialStep.PlaceDevice:

                titleText.text =
                    "PLACE DEVICE";

                descriptionText.text =
                    "Click a valid green area to place.\n" +
                    "Q / E : Rotate";

                break;

            case TutorialStep.SelectPlacedDevice:

                titleText.text =
                    "EDIT DEVICE";

                descriptionText.text =
                    "Press ESC, then click a placed device.\n" +
                    "You can change its settings.";

                break;

            case TutorialStep.StartProduction:

                titleText.text =
                    "START PRODUCTION";

                descriptionText.text =
                    "Adjust your devices and press START.\n" +
                    "Try to reach the production goal.";

                break;

            case TutorialStep.CheckResult:

                titleText.text =
                    "CHECK RESULT";

                descriptionText.text =
                    "Check the production result.\n" +
                    "Retry if the factory is not repaired.";

                break;

            case TutorialStep.Completed:

                tutorialPanel.SetActive(false);

                break;
        }
    }

    public void SkipTutorial()
    {
        CompleteTutorial();
    }

    private void CompleteTutorial()
    {
        if (!tutorialActive)
            return;

        tutorialActive = false;

        CurrentStep =
            TutorialStep.Completed;

        UnsubscribeEvents();

        FactoryProgress.CompleteTutorial();

        tutorialPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }
}
