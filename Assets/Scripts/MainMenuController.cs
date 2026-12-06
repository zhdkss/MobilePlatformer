using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Главное меню: выбор уровня по сохранению, громкость, сброс прогресса с подтверждением.
public class MainMenuController : MonoBehaviour
{
    public LevelData[] levels;
    public Button[] levelButtons;        // кнопка i запускает levels[i]
    public TMP_Text[] levelLabels;
    public TMP_Text bestScoreLabel;
    public Slider musicSlider;
    public Slider sfxSlider;
    public GameObject levelSelectPanel;
    public GameObject confirmPanel;

    void Start()
    {
        SaveSystem.ApplySettings();
        musicSlider.SetValueWithoutNotify(SaveSystem.Data.musicVolume);
        sfxSlider.SetValueWithoutNotify(SaveSystem.Data.sfxVolume);
        levelSelectPanel.SetActive(false);
        confirmPanel.SetActive(false);
        foreach (TMP_Text label in levelLabels) Loc.Fit(label);
        Loc.Fit(bestScoreLabel);
        Loc.Changed += Refresh;
        Refresh();
    }

    void OnDestroy() { Loc.Changed -= Refresh; }

    // Закрытые уровни серые и не нажимаются
    void Refresh()
    {
        for (int i = 0; i < levels.Length; i++)
        {
            bool open = SaveSystem.IsUnlocked(levels[i].levelNumber);
            levelButtons[i].interactable = open;
            levelLabels[i].text = open ? Loc.Get("LEVEL {0}", levels[i].levelNumber) : Loc.Get("LOCKED");
        }
        bestScoreLabel.text = Loc.Get("BEST SCORE: {0}", SaveSystem.Data.bestScore);
    }

    public void OpenLevelSelect() { Refresh(); levelSelectPanel.SetActive(true); }
    public void CloseLevelSelect() { levelSelectPanel.SetActive(false); }

    public void PlayLevel(int index)
    {
        if (!SaveSystem.IsUnlocked(levels[index].levelNumber)) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(levels[index].sceneName);
    }

    public void OnMusicVolumeChanged(float value) { SaveSystem.SetMusicVolume(value); }
    public void OnSfxVolumeChanged(float value) { SaveSystem.SetSfxVolume(value); }

    public void AskReset() { confirmPanel.SetActive(true); }
    public void CancelReset() { confirmPanel.SetActive(false); }

    public void ConfirmReset()
    {
        SaveSystem.ResetProgress();
        confirmPanel.SetActive(false);
        Refresh();
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) SaveSystem.Save();
    }
}
