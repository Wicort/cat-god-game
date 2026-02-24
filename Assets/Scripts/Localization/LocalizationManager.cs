using UnityEngine;

namespace CatGodGame.Localization
{
    public class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance { get; private set; }
        
        [Header("Localization Settings")]
        public SystemLanguage currentLanguage = SystemLanguage.Russian;
        
        public static event UnityEngine.Events.UnityAction<SystemLanguage> OnLanguageChanged;
        
        private LocalizationData _currentLocalization;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadSavedLanguage();
                LoadCurrentLocalization();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void LoadSavedLanguage()
        {
            if (PlayerPrefs.HasKey("SelectedLanguage"))
            {
                string languageString = PlayerPrefs.GetString("SelectedLanguage");
                if (System.Enum.TryParse<SystemLanguage>(languageString, out SystemLanguage savedLanguage))
                {
                    var availableLanguages = LocalizationLoader.AvailableLanguages;
                    if (availableLanguages.Contains(savedLanguage))
                    {
                        currentLanguage = savedLanguage;
                    }
                    else
                    {
                        // Fallback to first available language
                        currentLanguage = availableLanguages.Count > 0 ? availableLanguages[0] : SystemLanguage.English;
                        Debug.LogWarning($"Saved language {savedLanguage} not available, using {currentLanguage}");
                    }
                }
                else
                {
                    // Fallback to first available language
                    var availableLanguages = LocalizationLoader.AvailableLanguages;
                    currentLanguage = availableLanguages.Count > 0 ? availableLanguages[0] : SystemLanguage.English;
                    Debug.LogWarning($"Invalid saved language string: {languageString}, using {currentLanguage}");
                }
            }
            else
            {
                // Auto-detect system language if available, otherwise use first available
                var availableLanguages = LocalizationLoader.AvailableLanguages;
                if (availableLanguages.Contains(Application.systemLanguage))
                {
                    currentLanguage = Application.systemLanguage;
                }
                else
                {
                    currentLanguage = availableLanguages.Count > 0 ? availableLanguages[0] : SystemLanguage.English;
                }
            }
        }
        
        private void LoadCurrentLocalization()
        {
            _currentLocalization = LocalizationLoader.GetLocalization(currentLanguage);
            Debug.Log($"Loaded localization for {currentLanguage}: {_currentLocalization != null}");
        }
        
        public void SetLanguage(SystemLanguage language)
        {
            if (currentLanguage != language)
            {
                currentLanguage = language;
                PlayerPrefs.SetString("SelectedLanguage", language.ToString());
                PlayerPrefs.Save();
                LoadCurrentLocalization();
                OnLanguageChanged?.Invoke(language);
            }
        }
        
        public string GetLocalizedText(string key)
        {
            if (_currentLocalization == null)
            {
                Debug.LogWarning("No localization loaded!");
                return $"[{key}]";
            }
            
            Debug.Log($"Getting text for key: {key}, Current language: {currentLanguage}");
            
            string[] keys = key.Split('.');
            object current = _currentLocalization;
            
            foreach (string k in keys)
            {
                if (current is LocalizationData data)
                {
                    // Top level: phases, ritual, special
                    if (k == "phases")
                        current = data.phases;
                    else if (k == "ritual")
                        current = data.ritual;
                    else if (k == "special")
                        current = data.special;
                    else
                        return $"[{key}]";
                }
                else if (current is LocalizationData.PhaseDialogue[] phases && int.TryParse(k, out int phaseIndex))
                {
                    if (phaseIndex >= 0 && phaseIndex < phases.Length)
                        current = phases[phaseIndex];
                    else
                        return $"[{key}]";
                }
                else if (current is LocalizationData.PhaseDialogue phase)
                {
                    if (k == "phrases")
                        current = phase.phrases;
                    else
                        return $"[{key}]";
                }
                else if (current is LocalizationData.RitualDialogue ritual)
                {
                    var field = typeof(LocalizationData.RitualDialogue).GetField(k);
                    if (field != null)
                        current = field.GetValue(ritual);
                    else
                        return $"[{key}]";
                }
                else if (current is LocalizationData.SpecialDialogue special)
                {
                    var field = typeof(LocalizationData.SpecialDialogue).GetField(k);
                    if (field != null)
                        current = field.GetValue(special);
                    else
                        return $"[{key}]";
                }
                else if (current is string[] array && int.TryParse(k, out int arrayIndex))
                {
                    if (arrayIndex >= 0 && arrayIndex < array.Length)
                        return array[arrayIndex];
                    else
                        return $"[{key}]";
                }
                else if (current is string str)
                {
                    return str;
                }
                else
                {
                    return $"[{key}]";
                }
            }
            
            return $"[{key}]";
        }
        
        public string GetPhrase(int phase, int phraseIndex)
        {
            return GetLocalizedText($"phases.{phase}.phrases.{phraseIndex}");
        }
        
        public string GetRitualWaitComment(int index)
        {
            return GetLocalizedText($"ritual.waitComments.{index}");
        }
        
        public string GetTeleportPhrase(int index)
        {
            return GetLocalizedText($"ritual.teleportPhrases.{index}");
        }
        
        public string GetSpecialDialogue(string key)
        {
            return GetLocalizedText($"special.{key}");
        }
        
        public SystemLanguage GetCurrentLanguage()
        {
            return currentLanguage;
        }
        
        public void ToggleLanguage()
        {
            var availableLanguages = LocalizationLoader.AvailableLanguages;
            int currentIndex = availableLanguages.IndexOf(currentLanguage);
            int nextIndex = (currentIndex + 1) % availableLanguages.Count;
            
            if (availableLanguages.Count > 0)
            {
                SetLanguage(availableLanguages[nextIndex]);
            }
        }
        
        public int GetPhraseCount(int phase)
        {
            if (_currentLocalization?.phases == null || phase < 0 || phase >= _currentLocalization.phases.Length)
                return 0;
                
            return _currentLocalization.phases[phase]?.phrases?.Length ?? 0;
        }
    }
}
