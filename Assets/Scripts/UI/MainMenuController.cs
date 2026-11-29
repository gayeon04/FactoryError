
using UnityEngine;
using UnityEngine.SceneManagement;
using static System.Net.Mime.MediaTypeNames;

public class MainMenuController : MonoBehaviour
{
    public GameObject resetConfirmPanel;

    private void Start()
    {
        resetConfirmPanel.SetActive(false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("FactoryMap");
    }

    public void OpenResetConfirm()
    {
        resetConfirmPanel.SetActive(true);
    }

    public void CancelReset()
    {
        resetConfirmPanel.SetActive(false);
    }

    public void ConfirmReset()
    {
        FactoryProgress.ResetProgress();

        resetConfirmPanel.SetActive(false);
    }

    public void QuitGame()
    {
        UnityEngine.Application.Quit();
    }
}
