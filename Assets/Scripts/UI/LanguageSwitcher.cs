using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CatGodGame.Localization;

namespace CatGodGame.UI
{
    public class LanguageSwitcher : MonoBehaviour
    {
        [Header("UI References")]
        public Button languageButton;
        public TMP_Text languageButtonText;
        
        private void Start()
        {
            if (languageButton != null)
            {
                languageButton.onClick.AddListener(ToggleLanguage);
            }
            
            UpdateButtonText();
            
            // Subscribe to language changes
            LocalizationManager.OnLanguageChanged += OnLanguageChanged;
        }
        
        private void OnDestroy()
        {
            LocalizationManager.OnLanguageChanged -= OnLanguageChanged;
        }
        
        private void ToggleLanguage()
        {
            LocalizationManager.Instance.ToggleLanguage();
        }
        
        private void OnLanguageChanged(SystemLanguage newLanguage)
        {
            UpdateButtonText();
        }
        
        private void UpdateButtonText()
        {
            if (languageButtonText != null)
            {
                var currentLanguage = LocalizationManager.Instance.GetCurrentLanguage();
                var availableLanguages = LocalizationLoader.AvailableLanguages;
                
                // Show current language code (RU, EN, etc.)
                string languageCode = LocalizationLoader.GetLanguageCode(currentLanguage);
                languageButtonText.text = languageCode.ToUpperInvariant();
                
                // Debug info
                Debug.Log($"Language switch updated: {currentLanguage} ({languageCode})");
                Debug.Log($"Available languages: {string.Join(", ", availableLanguages)}");
            }
        }
    }
}
