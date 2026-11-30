
using UnityEngine;

public static class FactoryProgress
{
    public const int TotalStages = 5;

    private const string ProductKey =
        "Factory_ProductObtained";

    private static string ClearKey(int id)
    {
        return $"Factory_Stage_{id}_Clear";
    }

    private static string ScoreKey(int id)
    {
        return $"Factory_Stage_{id}_BestScore";
    }

    public static bool IsCleared(int id)
    {
        return PlayerPrefs.GetInt(ClearKey(id), 0) == 1;
    }

    public static int GetBestScore(int id)
    {
        return PlayerPrefs.GetInt(ScoreKey(id), 0);
    }

    public static void RecordClear(int id, int score)
    {
        if (id < 1 || id > TotalStages)
            return;

        PlayerPrefs.SetInt(ClearKey(id), 1);

        int bestScore = GetBestScore(id);

        if (score > bestScore)
        {
            PlayerPrefs.SetInt(ScoreKey(id), score);
        }
        PlayerPrefs.DeleteKey(TutorialKey);
        PlayerPrefs.Save();
    }

    public static int GetClearedCount()
    {
        int count = 0;

        for (int i = 1; i <= TotalStages; i++)
        {
            if (IsCleared(i))
                count++;
        }

        return count;
    }

    public static bool IsFactoryRepaired()
    {
        return GetClearedCount() == TotalStages;
    }

    public static float GetProgress()
    {
        return (float)GetClearedCount() / TotalStages;
    }

    public static bool IsProductObtained()
    {
        return PlayerPrefs.GetInt(ProductKey, 0) == 1;
    }

    public static void ObtainProduct()
    {
        if (!IsFactoryRepaired())
            return;

        PlayerPrefs.SetInt(ProductKey, 1);
        PlayerPrefs.Save();
    }

    public static void ResetProgress()
    {
        for (int i = 1; i <= TotalStages; i++)
        {
            PlayerPrefs.DeleteKey(ClearKey(i));
            PlayerPrefs.DeleteKey(ScoreKey(i));
        }

        PlayerPrefs.DeleteKey(ProductKey);

        PlayerPrefs.Save();
    }

    private const string TutorialKey =
    "Factory_TutorialCompleted";

    public static bool IsTutorialCompleted()
    {
        return PlayerPrefs.GetInt(TutorialKey, 0) == 1;
    }

    public static void CompleteTutorial()
    {
        PlayerPrefs.SetInt(TutorialKey, 1);
        PlayerPrefs.Save();
    }
}
