using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using CatGodGame.Localization;
using CatGodGame.Dialogue;
using CatGodGame.Data;

namespace CatGodGame
{
    public class CatGodGame : MonoBehaviour
    {
    [Header("UI References")]
    public Button feederButton;
    public Button fakeDestroyButton;
    public Image catImage;
    public Image backgroundImage;
    public Slider progressBar;
    
    [Header("Localization")]
    public GameConfig gameConfig; 

    [Header("Sprites by Phase")]
    public Sprite[] catSprites; // 5 sprites: [0] normal, [1] laurel, [2] floating, [3] cosmic, [4] void
    public Sprite[] backgroundSprites; // 5 sprites: [0] normal, [1] laurel, [2] floating, [3] cosmic, [4] void


    [Header("Game Settings")]
    public float phase2TeleportDelay = 0.1f;
    public float phase3BaseDelay = 12f;
    public int maxFakeDestroyClicks = 3;

    [Header("Phase Thresholds (adjust in Inspector)")]
    public int phase1Threshold = 4;   // фаза 1
    public int phase2Threshold = 8;   // фаза 2 (начало ритуала)
    public int phase3Threshold = 15;  // фаза 3 (после ритуала)
    public int phase4Threshold = 26;  // фаза 4 (финал)

    private int _fishCount = 0;
    private int _currentPhase = 0;
    private Coroutine _activeCoroutine;
    private int _fakeDestroyClicks = 0;
    private bool _inTeleportPhase = false;
    private bool _inPhase4 = false;
    private bool _gameActive = true;
    private Coroutine _dialogueClearCoroutine;
    private int _teleportPhraseIndex = 0;
    private Vector2 _catStartPosition;

    private int _ritualStage = 0; // 0 = not started, 1 = wait, 2 = stillness, 3 = hold, 4 = completed

    void Start()
    {
        InitializeManagers();
        LoadProgress();
        SetupUI();

        if (fakeDestroyButton != null) fakeDestroyButton.gameObject.SetActive(false);
        if (progressBar != null) progressBar.gameObject.SetActive(false);

        feederButton.onClick.AddListener(OnFeederClicked);
        if (fakeDestroyButton != null) fakeDestroyButton.onClick.AddListener(OnFakeDestroyClicked);

        // Initialize ritual if already in phase 2
        if (_currentPhase == 2 && _ritualStage == 0)
        {
            _ritualStage = 1;
            DialogueManager.Instance.ShowSpecificPhrase("ritualStart");
        }

        DialogueManager.Instance.ShowNextPhrase(_currentPhase);
    }

    void Update()
    {
        // Phase 1: teleport cat if clicked outside UI
        if (_inTeleportPhase && !_inPhase4 && _gameActive)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (!EventSystem.current.IsPointerOverGameObject())
                {
                    StartCoroutine(TeleportCatToMouse());
                }
            }
        }

        // Phase 4: jitter fake button
        if (_inPhase4 && fakeDestroyButton != null && fakeDestroyButton.gameObject.activeSelf)
        {
            float jitter = Mathf.Sin(Time.time * 15f) * 20f;
            fakeDestroyButton.transform.localPosition += new Vector3(jitter * Time.deltaTime, 0, 0);
        }        
    }

    void SetupUI()
    {
        UpdateCatAppearance();
        feederButton.interactable = true;

        if (catImage != null)
            _catStartPosition = catImage.rectTransform.position;
    }
    
    void InitializeManagers()
    {
        // Ensure managers exist
        if (LocalizationManager.Instance == null)
        {
            Debug.LogError("LocalizationManager not found in scene!");
        }
        
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager not found in scene!");
        }
        else
        {
            // Set dialogue data reference
            // No longer needed - using JSON localization
        }
    }

    void OnFeederClicked()
    {
        if (!_gameActive) return;

        if (_currentPhase == 1)
        {
            FeedCat();
            return;
        }

        if (_currentPhase == 2)
        {
            if (_ritualStage == 0)
            {
                _ritualStage = 1;
                DialogueManager.Instance.ShowSpecificPhrase("ritualStart");
            }

            switch (_ritualStage)
            {
                case 1:
                    StartRitualWait();
                    break;
                case 2:
                    StartRitualStillness();
                    break;
                case 3:
                    StartRitualHold();
                    break;
                default: 
                    FeedCat();
                    break;
            }
        }
        else if (_currentPhase == 4)
        {
            DialogueManager.Instance.ShowSpecificPhrase("phase4Final");
            Invoke(nameof(RestartGame), 5f);
            _gameActive = false;
        }
        else
        {
            FeedCat();
        }
    }

    void FeedCat()
    {
        _fishCount++;
        SaveProgress();

        int newPhase = _currentPhase;
        if (_fishCount >= phase4Threshold) newPhase = 4;
        else if (_fishCount >= phase3Threshold) newPhase = 3;
        else if (_fishCount >= phase2Threshold) newPhase = 2;
        else if (_fishCount >= phase1Threshold) newPhase = 1;
        else newPhase = 0;

        bool phaseChanged = (newPhase != _currentPhase);
        _currentPhase = newPhase;

        if (_currentPhase == 2 && _ritualStage == 0)
        {
            _ritualStage = 1;
            DialogueManager.Instance.ShowSpecificPhrase("ritualStart");
        }

        if (_ritualStage >= 4 && _currentPhase < 3)
        {
            _currentPhase = 3;
            phaseChanged = true; 
        }

        if (_currentPhase == 4)
        {
            if (fakeDestroyButton != null)
                fakeDestroyButton.gameObject.SetActive(false);
            _inPhase4 = false;
        }

        UpdateCatAppearance();
        _inTeleportPhase = (_currentPhase == 1);

        if (phaseChanged)
        {
            if (_currentPhase == 1)
            {
                DialogueManager.Instance.ShowSpecificPhrase("phase1TeleportHint");
            }
            else if (_currentPhase == 3 && !_inPhase4)
            {
                _inPhase4 = true;
                if (fakeDestroyButton != null)
                    fakeDestroyButton.gameObject.SetActive(true);
                DialogueManager.Instance.ShowSpecificPhrase("phase3FakeDestroyHint");
            }
        }

        DialogueManager.Instance.ShowNextPhrase(_currentPhase);
    }

    #region Ritual Stages

    void StartRitualWait()
    {
        if (_activeCoroutine != null) StopCoroutine(_activeCoroutine);
        _activeCoroutine = StartCoroutine(RitualWait());
    }

    IEnumerator RitualWait()
    {
        if (progressBar != null) progressBar.gameObject.SetActive(true);
        float elapsed = 0f;
        float total = 12f;
        int lastCommentIndex = -1;

        while (elapsed < total)
        {
            elapsed += Time.deltaTime;
            if (progressBar != null) progressBar.value = elapsed / total;

            int commentIndex = (int)(elapsed / 3f) - 1;
            if (commentIndex != lastCommentIndex && commentIndex >= 0)
            {
                DialogueManager.Instance.ShowRitualWaitComment(commentIndex);
                lastCommentIndex = commentIndex;
            }

            yield return null;
        }

        if (progressBar != null) progressBar.gameObject.SetActive(false);
        catImage.rectTransform.position = _catStartPosition;
        _ritualStage = 2;
        _fishCount++;
        SaveProgress();
        DialogueManager.Instance.ShowSpecificPhrase("ritualStillnessInstruction");

        if (progressBar != null) progressBar.gameObject.SetActive(false);
    }

    void StartRitualStillness()
    {
        if (_activeCoroutine != null) StopCoroutine(_activeCoroutine);
        _activeCoroutine = StartCoroutine(RitualStillness());
    }

    IEnumerator RitualStillness()
    {
        DialogueManager.Instance.ShowSpecificPhrase("ritualStillnessInstruction");
        yield return new WaitForSeconds(1f);

        Vector2 startPos = Mouse.current.position.ReadValue();
        float elapsed = 0f;
        float total = 8f;

        while (elapsed < total)
        {
            Vector2 currentPos = Mouse.current.position.ReadValue();
            if (Vector2.Distance(currentPos, startPos) > 5f)
            {
                DialogueManager.Instance.ShowSpecificPhrase("ritualStillnessFail");
                _ritualStage = 1;
                yield break;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        catImage.rectTransform.position = _catStartPosition;
        _ritualStage = 3;
        _fishCount++;
        SaveProgress();
        DialogueManager.Instance.ShowSpecificPhrase("ritualHoldInstruction");
        
    }

    void StartRitualHold()
    {
        if (_activeCoroutine != null) StopCoroutine(_activeCoroutine);
        _activeCoroutine = StartCoroutine(RitualHold());
    }

    IEnumerator RitualHold()
    {
        DialogueManager.Instance.ShowSpecificPhrase("ritualHoldInstruction");
        yield return new WaitForSeconds(1f);

        float elapsed = 0f;
        float total = 6f;

        while (elapsed < total)
        {
            if (!Mouse.current.leftButton.isPressed)
            {
                DialogueManager.Instance.ShowSpecificPhrase("ritualHoldFail");
                _ritualStage = 1;
                yield break;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        catImage.rectTransform.position = _catStartPosition;
        _ritualStage = 4;
        _fishCount++;
        SaveProgress();
        _currentPhase = 3;
        UpdateCatAppearance();

        if (fakeDestroyButton != null)
        {
            fakeDestroyButton.gameObject.SetActive(true);
            _inPhase4 = true;
        }

        DialogueManager.Instance.ShowSpecificPhrase("ritualCompleted");
    }

    #endregion

    IEnumerator TeleportCatToMouse()
    {
        yield return new WaitForSeconds(phase2TeleportDelay);
        Vector2 mousePos = Mouse.current.position.ReadValue();
        catImage.rectTransform.position = mousePos;

        DialogueManager.Instance.ShowTeleportPhrase(_teleportPhraseIndex);
        _teleportPhraseIndex = (_teleportPhraseIndex + 1) % 5; // TODO: Get from localization

        yield return new WaitForSeconds(1f);
        catImage.rectTransform.position = _catStartPosition;
    }

    void OnFakeDestroyClicked()
    {
        _fakeDestroyClicks++;
        catImage.color = Color.clear;
        Invoke(nameof(ResetCatColor), 0.1f);

        if (_fakeDestroyClicks >= maxFakeDestroyClicks)
        {
            if (fakeDestroyButton != null) fakeDestroyButton.gameObject.SetActive(false);
            DialogueManager.Instance.ShowSpecificPhrase("phase4Final");
            _inPhase4 = false;
            _fakeDestroyClicks = 0;
        }
        else
        {
            float scale = 1f + _fakeDestroyClicks * 0.2f;
            catImage.rectTransform.localScale = Vector3.one * scale;
            DialogueManager.Instance.ShowNextPhrase(_currentPhase);
        }
    }

    void ResetCatColor()
    {
        catImage.color = Color.white;
    }

    void UpdateCatAppearance()
    {
        if (catSprites == null || catSprites.Length == 0) return;
        if (backgroundSprites == null || backgroundSprites.Length == 0) return;
        
        int index = Mathf.Clamp(_currentPhase, 0, catSprites.Length - 1);
        index = Mathf.Min(index, backgroundSprites.Length - 1);
        
        Debug.Log($"UpdateCatAppearance: Phase {_currentPhase}, Index {index}");
        
        catImage.sprite = catSprites[index];
        backgroundImage.sprite = backgroundSprites[index];
    }


    void RestartGame()
    {
        _fishCount = 0;
        _currentPhase = 0;
        _ritualStage = 0;
        _inTeleportPhase = false;
        _inPhase4 = false;
        _gameActive = true;
        _fakeDestroyClicks = 0;
        if (fakeDestroyButton != null) fakeDestroyButton.gameObject.SetActive(false);
        if (progressBar != null) progressBar.gameObject.SetActive(false);
        SaveProgress();
        SetupUI();
        DialogueManager.Instance.ShowSpecificPhrase("gameRestart");
    }

    void SaveProgress()
    {
        PlayerPrefs.SetInt("CatGod_FishCount", _fishCount);
        PlayerPrefs.SetInt("CatGod_RitualStage", _ritualStage);
        PlayerPrefs.Save();
    }

    void LoadProgress()
    {
        _fishCount = PlayerPrefs.GetInt("CatGod_FishCount", 0);
        _ritualStage = PlayerPrefs.GetInt("CatGod_RitualStage", 0);

        if (_fishCount >= phase4Threshold) _currentPhase = 4;
        else if (_fishCount >= phase3Threshold) _currentPhase = 3;
        else if (_fishCount >= phase2Threshold) _currentPhase = 2;
        else if (_fishCount >= phase1Threshold) _currentPhase = 1;
        else _currentPhase = 0;

        if (_currentPhase == 2 && _ritualStage == 0)
        {
            _ritualStage = 1;
        }

        if (_ritualStage >= 4 && _currentPhase < 3)
        {
            _currentPhase = 3;
        }

        _inTeleportPhase = (_currentPhase == 1);
        _inPhase4 = (_currentPhase == 3 && _ritualStage >= 4);
    }
}
}
