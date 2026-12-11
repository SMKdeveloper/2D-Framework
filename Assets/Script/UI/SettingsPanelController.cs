using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;

public class SettingsPanelController : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Button languageSelectorButton;

    private void Start()
    {
        languageSelectorButton.onClick.AddListener(ToggleLanguage);
        
        if (MusicManager.Instance != null)
            musicSlider.onValueChanged.AddListener(MusicManager.Instance.SetVolume);
    }

    private void OnEnable()
    {
        // Aggiorna lo slider ogni volta che il pannello viene aperto
        if (MusicManager.Instance != null)
            musicSlider.SetValueWithoutNotify(MusicManager.Instance.backgroundVolume);
    }

    private void ToggleLanguage()
    {
        SoundEffectManager.Play("ButtonClick");

        if (!LocalizationSettings.InitializationOperation.IsDone) return;

        string currentCode = LocalizationSettings.SelectedLocale.Identifier.Code;
        string nextCode = currentCode.StartsWith("en") ? "it" : "en";

        var targetLocale = LocalizationSettings.AvailableLocales.Locales
            .Find(locale => locale.Identifier.Code.StartsWith(nextCode));

        if (targetLocale != null)
            LocalizationSettings.SelectedLocale = targetLocale;
    }
}