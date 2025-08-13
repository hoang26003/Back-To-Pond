using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public void CheckLevelComplete()
    {
        string currentLevel = SceneManager.GetActiveScene(using System.Collections;
        using System.Collections.Generic;
        using UnityEngine;
        using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
    {
        public List<FrogBehavior> allFrogs;

        public void RegisterFrog(FrogBehavior frog)
        {
            if (!allFrogs.Contains(frog))
            {
                allFrogs.Add(frog);
            }
        }

        public void CheckLevelComplete()
        {
            foreach (FrogBehavior frog in allFrogs)
            {
                if (frog.IsCrying())
                    return;
            }
            Debug.Log("Hoàn thành cấp độ");

            string currentLevel = SceneManager.GetActiveScene().name;
            string nextLevel = GetNextLevel(currentLevel);

            if (!string.IsNullOrEmpty(nextLevel))
            {
                PlayerPrefs.SetInt(nextLevel, 1);
                PlayerPrefs.Save();
            }

            if (currentLevel == "Level1")
            {
                PlayerPrefs.SetInt("Level1", 1);
                PlayerPrefs.Save();
            }

            StartCoroutine(WaitAndLoadMenu());
        }

        string GetNextLevel(string currentLevel)
        {
            switch (currentLevel)
            {
                case "Level1": return "Level2";
                case "Level2": return "Level3";
                case "Level3": return "Level4";
                case "Level4": return "Level5";
                case "Level5": return "Level6";
                case "Level6": return "Level7";
                case "Level7": return "Level8";
                case "Level8": return "Level9";
                default: return null;
            }
        }
        private IEnumerator WaitAndLoadMenu()
        {
            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene("MenuLevel");
        }
    }).name;
        string nextLevel = GetNextLevel(currentLevel);

        if (!string.IsNullOrEmpty(nextLevel))
        {
            PlayerPrefs.SetInt(nextLevel, 1);
            PlayerPrefs.Save();
        }

        if (currentLevel == "Level1")
        {
            PlayerPrefs.SetInt("Level1", 1);
            PlayerPrefs.Save();
        }

        StartCoroutine(WaitAndLoadMenu());
    }

    string GetNextLevel(string currentLevel)
    {
        switch (currentLevel)
        {
            case "Level1": return "Level2";
            case "Level2": return "Level3";
            case "Level3": return "Level4";
            case "Level4": return "Level5";
            case "Level5": return "Level6";
            case "Level6": return "Level7";
            case "Level7": return "Level8";
            case "Level8": return "Level9";
            default: return null;
        }
    }
    private IEnumerator WaitAndLoadMenu()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("MenuLevel");
    }
}