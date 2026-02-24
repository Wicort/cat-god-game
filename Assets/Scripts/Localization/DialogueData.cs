using UnityEngine;

namespace CatGodGame.Localization
{
    [CreateAssetMenu(fileName = "DialogueData", menuName = "Cat God Game/Dialogue Data")]
    public class DialogueData : ScriptableObject
    {
        [System.Serializable]
        public class LocalizedPhrase
        {
            public string russian;
            public string english;
            
            public string GetText(SystemLanguage language)
            {
                return language switch
                {
                    SystemLanguage.Russian => russian,
                    SystemLanguage.English => english,
                    _ => english
                };
            }
        }
        
        [System.Serializable]
        public class PhaseDialogue
        {
            public LocalizedPhrase[] phrases;
        }
        
        [System.Serializable]
        public class RitualDialogue
        {
            public LocalizedPhrase[] waitComments;
            public LocalizedPhrase[] teleportPhrases;
            
            [Header("Key Ritual Phrases")]
            public LocalizedPhrase ritualStart;
            public LocalizedPhrase ritualWaitInstruction;
            public LocalizedPhrase ritualStillnessInstruction;
            public LocalizedPhrase ritualHoldInstruction;
            public LocalizedPhrase ritualStillnessFail;
            public LocalizedPhrase ritualHoldFail;
            public LocalizedPhrase ritualCompleted;
        }
        
        [Header("Phase Dialogues")]
        public PhaseDialogue[] phaseDialogues;
        
        [Header("Ritual Specific Dialogues")]
        public RitualDialogue ritualDialogue;
        
        [Header("Special Dialogues")]
        public LocalizedPhrase phase1TeleportHint;
        public LocalizedPhrase phase3FakeDestroyHint;
        public LocalizedPhrase phase4Final;
        public LocalizedPhrase gameRestart;
        
        public LocalizedPhrase GetPhrase(int phase, int phraseIndex)
        {
            if (phase < 0 || phase >= phaseDialogues.Length)
                return new LocalizedPhrase { russian = "", english = "" };
                
            var phaseDialogue = phaseDialogues[phase];
            if (phraseIndex < 0 || phraseIndex >= phaseDialogue.phrases.Length)
                return new LocalizedPhrase { russian = "", english = "" };
                
            return phaseDialogue.phrases[phraseIndex];
        }
        
        public int GetPhraseCount(int phase)
        {
            if (phase < 0 || phase >= phaseDialogues.Length)
                return 0;
                
            return phaseDialogues[phase].phrases.Length;
        }
        
        public LocalizedPhrase GetRitualWaitComment(int index)
        {
            if (index < 0 || index >= ritualDialogue.waitComments.Length)
                return new LocalizedPhrase { russian = "", english = "" };
                
            return ritualDialogue.waitComments[index];
        }
        
        public LocalizedPhrase GetTeleportPhrase(int index)
        {
            if (index < 0 || index >= ritualDialogue.teleportPhrases.Length)
                return new LocalizedPhrase { russian = "", english = "" };
                
            return ritualDialogue.teleportPhrases[index];
        }
    }
}
