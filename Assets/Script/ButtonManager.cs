using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    [Header("Music")]
    private bool isMusicOn = true;
    public AudioSource musicSource;
    public Image musicButtonImage;
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;

    public void OnStartPress()
    {
        SceneManager.LoadScene("MenuLevel");
    }
    public void OnBackPress()
    {
        SceneManager.LoadScene("MenuLevel");
    }
    public void OnHomePress()
    {
        SceneManager.LoadScene("Menu");
    }
    public void OnReplayPress()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
    }
    public void OnToggleMusic()
    {
        isMusicOn = !isMusicOn;

        if (isMusicOn)
        {
            musicSource.Play();
            musicButtonImage.sprite = musicOnSprite;
        }
        else
        {
            musicSource.Pause();
            musicButtonImage.sprite = musicOffSprite;
        }
    }
}
