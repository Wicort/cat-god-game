using System.Collections.Generic;
using UnityEngine;

namespace CatGodGame.Localization
{
    public class LocalizationLoader : MonoBehaviour
    {
        private static Dictionary<string, LocalizationData> _loadedLocalizations = new Dictionary<string, LocalizationData>();
        private static List<SystemLanguage> _availableLanguages = new List<SystemLanguage>();
        
        public static List<SystemLanguage> AvailableLanguages => _availableLanguages;
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            LoadAllLocalizations();
        }
        
        private static void LoadAllLocalizations()
        {
            _loadedLocalizations.Clear();
            _availableLanguages.Clear();
            
            // Load all JSON files from Resources/Localization folder
            TextAsset[] jsonFiles = Resources.LoadAll<TextAsset>("Localization");
            
            foreach (TextAsset jsonFile in jsonFiles)
            {
                string fileName = jsonFile.name;
                
                if (TryParseLanguageCode(fileName, out SystemLanguage language))
                {
                    try
                    {
                        LocalizationData data = JsonUtility.FromJson<LocalizationData>(jsonFile.text);
                        
                        _loadedLocalizations[fileName] = data;
                        _availableLanguages.Add(language);
                        
                        Debug.Log($"Loaded localization for {language} from {fileName}.json");
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Failed to load localization from {fileName}: {e.Message}");
                    }
                }
            }
            
            if (_availableLanguages.Count == 0)
            {
                Debug.LogWarning("No localization files found in Resources/Localization folder!");
            }
        }
        
        private static bool TryParseLanguageCode(string code, out SystemLanguage language)
        {
            var languageMap = new Dictionary<string, SystemLanguage>
            {
                {"ru", SystemLanguage.Russian},
                {"en", SystemLanguage.English},
                {"tr", SystemLanguage.Turkish},
                {"de", SystemLanguage.German},
                {"fr", SystemLanguage.French},
                {"es", SystemLanguage.Spanish},
                {"it", SystemLanguage.Italian},
                {"pt", SystemLanguage.Portuguese},
                {"pl", SystemLanguage.Polish},
                {"ja", SystemLanguage.Japanese},
                {"zh", SystemLanguage.Chinese},
                {"ko", SystemLanguage.Korean}
            };
            
            code = code.ToLowerInvariant();
            
            if (languageMap.TryGetValue(code, out language))
            {
                return true;
            }
            
            // Try 2-letter codes
            if (code.Length == 2)
            {
                foreach (var kvp in languageMap)
                {
                    if (kvp.Key.StartsWith(code))
                    {
                        language = kvp.Value;
                        return true;
                    }
                }
            }
            
            return false;
        }
        
        public static LocalizationData GetLocalization(SystemLanguage language)
        {
            string languageCode = GetLanguageCode(language);
            
            if (_loadedLocalizations.TryGetValue(languageCode, out LocalizationData data))
            {
                return data;
            }
            
            Debug.LogWarning($"Localization not found for {language}, falling back to English");
            _loadedLocalizations.TryGetValue("en", out data);
            return data;
        }
        
        public static string GetLanguageCode(SystemLanguage language)
        {
            var reverseMap = new Dictionary<SystemLanguage, string>
            {
                {SystemLanguage.Russian, "ru"},
                {SystemLanguage.English, "en"},
                {SystemLanguage.Turkish, "tr"},
                {SystemLanguage.German, "de"},
                {SystemLanguage.French, "fr"},
                {SystemLanguage.Spanish, "es"},
                {SystemLanguage.Italian, "it"},
                {SystemLanguage.Portuguese, "pt"},
                {SystemLanguage.Polish, "pl"},
                {SystemLanguage.Japanese, "ja"},
                {SystemLanguage.Chinese, "zh"},
                {SystemLanguage.Korean, "ko"}
            };
            
            return reverseMap.TryGetValue(language, out string code) ? code : "en";
        }
        
        public static void ReloadLocalizations()
        {
            LoadAllLocalizations();
        }
    }
}
