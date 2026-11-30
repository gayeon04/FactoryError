
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndingController : MonoBehaviour
{
    [Header("Product")]
    public RectTransform finalProduct;
    public RectTransform startPoint;
    public RectTransform endPoint;

    [Header("UI")]
    public TMP_Text titleText;
    public TMP_Text resultText;
    public Button mapButton;

    [Header("Animation")]
    public float moveDuration = 3f;

    private void Start()
    {
        if (!FactoryProgress.IsFactoryRepaired())
        {
            SceneManager.LoadScene("FactoryMap");
            return;
        }

        finalProduct.gameObject.SetActive(false);

        resultText.gameObject.SetActive(false);

        mapButton.gameObject.SetActive(false);

        StartCoroutine(PlayEnding());
    }

    private IEnumerator PlayEnding()
    {
        titleText.text = "FACTORY RESTORED";

        yield return new WaitForSecondsRealtime(1f);

        titleText.text = "PRODUCING...";

        finalProduct.anchoredPosition =
            startPoint.anchoredPosition;

        finalProduct.gameObject.SetActive(true);

        float elapsed = 0f;

        float duration =
            Mathf.Max(0.01f, moveDuration);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration);

            finalProduct.anchoredPosition =
                Vector2.Lerp(
                    startPoint.anchoredPosition,
                    endPoint.anchoredPosition,
                    t
                );

            yield return null;
        }

        finalProduct.anchoredPosition =
            endPoint.anchoredPosition;

        FactoryProgress.ObtainProduct();

        titleText.text = "PRODUCTION COMPLETE";

        resultText.text = "FINAL PRODUCT : 1 / 1";

        resultText.gameObject.SetActive(true);

        mapButton.gameObject.SetActive(true);
    }

    public void ReturnToMap()
    {
        SceneManager.LoadScene("FactoryMap");
    }
}
