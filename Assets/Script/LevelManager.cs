using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;

public class LevelManager : MonoBehaviour
{
    public Button[] levelButtons;  
    public string[] levelNames;   

    public static LevelManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);  
        }
    }

    void Start()
    {
        //PlayerPrefs.DeleteAll();
        //PlayerPrefs.Save();
        for (int i = 0; i < levelButtons.Length && i < levelNames.Length; i++)
        {
            Button btn = levelButtons[i];
            if (btn == null) continue;

            int index = i;
            string levelName = levelNames[i];

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnLevelButtonClick(index));

            bool unlocked = IsLevelUnlocked(levelName);

            btn.interactable = unlocked;
        }
    }
    public bool IsLevelUnlocked(string levelName)
    {
        if (levelName == "Level1")
        {
            return true;
        }
        return PlayerPrefs.GetInt(levelName, 0) == 1;  
    }

    public void UnlockLevel(string levelName)
    {
        PlayerPrefs.SetInt(levelName, 1);  
        PlayerPrefs.Save(); 
        Debug.Log("Mở khóa level: " + levelName);
    }
    public void OnLevelButtonClick(int index)
    {
        string levelName = levelNames[index];
        if (IsLevelUnlocked(levelName))
        {
            Debug.Log("Mở màn chơi " + levelName);
            SceneManager.LoadScene(levelName);
        }
        else
        {
            Debug.Log("Màn chơi này chưa mở khóa");
        }
    }
}
