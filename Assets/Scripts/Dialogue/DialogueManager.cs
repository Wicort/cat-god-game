using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CatGodGame.Localization;

namespace CatGodGame.Dialogue
{
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }
        
        [Header("References")]
        public Image dialogImage;
        public TMP_Text dialogueText;
        
        [Header("Settings")]
        public float dialogueDisplayTime = 4f;
        
        private Coroutine _dialogueClearCoroutine;
        private int[] _phasePhraseIndices = new int[5]; // 5 phases
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Start()
        {
            LocalizationManager.OnLanguageChanged += OnLanguageChanged;
        }
        
        private void OnDestroy()
        {
            LocalizationManager.OnLanguageChanged -= OnLanguageChanged;
        }
        
        private void OnLanguageChanged(SystemLanguage newLanguage)
        {
            // Refresh current dialogue if any is displayed
            if (dialogImage != null && dialogImage.gameObject.activeSelf)
            {
                // The text will be updated automatically through LocalizationManager
            }
        }
        
        public void ShowNextPhrase(int phase)
        {
            if (phase < 0 || phase >= _phasePhraseIndices.Length)
            {
                Debug.LogError($"Invalid phase: {phase}");
                return;
            }
            
            int currentIndex = _phasePhraseIndices[phase];
            int phraseCount = LocalizationManager.Instance.GetPhraseCount(phase);
            
            if (currentIndex >= phraseCount)
            {
                // Reset to beginning if we've shown all phrases
                currentIndex = 0;
                _phasePhraseIndices[phase] = 0;
            }
            
            string phrase = LocalizationManager.Instance.GetPhrase(phase, currentIndex);
            ShowDialogue(phrase);
            
            _phasePhraseIndices[phase]++;
        }
        
        public void ShowSpecificPhrase(string key)
        {
            string phrase = LocalizationManager.Instance.GetSpecialDialogue(key);
            ShowDialogue(phrase);
        }
        
        public void ShowRitualWaitComment(int index)
        {
            string comment = LocalizationManager.Instance.GetRitualWaitComment(index);
            ShowDialogue(comment);
        }
        
        public void ShowTeleportPhrase(int index)
        {
            string phrase = LocalizationManager.Instance.GetTeleportPhrase(index);
            ShowDialogue(phrase);
        }
        
        public void ResetPhaseProgress(int phase)
        {
            if (phase >= 0 && phase < _phasePhraseIndices.Length)
            {
                _phasePhraseIndices[phase] = 0;
            }
        }
        
        public void ResetAllProgress()
        {
            for (int i = 0; i < _phasePhraseIndices.Length; i++)
            {
                _phasePhraseIndices[i] = 0;
            }
        }
        
        private void ShowDialogue(string text)
        {
            if (dialogImage == null || dialogueText == null)
            {
                Debug.LogError("Dialogue components are not properly assigned!");
                return;
            }
            
            dialogImage.gameObject.SetActive(true);
            dialogueText.text = text;
            
            if (_dialogueClearCoroutine != null)
            {
                StopCoroutine(_dialogueClearCoroutine);
            }
            
            _dialogueClearCoroutine = StartCoroutine(ClearDialogueAfterDelay());
        }
        
        private IEnumerator ClearDialogueAfterDelay()
        {
            yield return new WaitForSeconds(dialogueDisplayTime);
            
            if (dialogImage != null && dialogueText != null)
            {
                dialogueText.text = "";
                dialogImage.gameObject.SetActive(false);
            }
            
            _dialogueClearCoroutine = null;
        }
        
        public void ForceHideDialogue()
        {
            if (_dialogueClearCoroutine != null)
            {
                StopCoroutine(_dialogueClearCoroutine);
                _dialogueClearCoroutine = null;
            }
            
            if (dialogImage != null && dialogueText != null)
            {
                dialogueText.text = "";
                dialogImage.gameObject.SetActive(false);
            }
        }
    }
}
